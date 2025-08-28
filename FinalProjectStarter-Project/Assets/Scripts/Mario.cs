using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.FilePathAttribute;
using static UnityEngine.RuleTile.TilingRuleOutput;


public class Mario : MonoBehaviour
{

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private new CapsuleCollider2D collider;

    private MarioController marioController;
    private MarioMovement marioMovement;
    private MarioState marioState;
    private EMarioGravityPull GravityPull;
    private Door currentDoor = null;
    private Vector2 stopSendingMeOutOfBoundsGodDamnIt;

    private float runningSegmentTimer = 0.0f;
    private float damagedTimer = 0.0f;

    private float previousAnimatorSpeed = 1.0f;
    private bool transformOrDamageAnimationIsRunning = false;
    float preventionOfMarioFallingThroughTheGround = 0.0f;
    float eulerAngZ = 0.0f;
    float currentY;
    float shiftAnimationTime = 0.0f;
    float flipAnimationTime = 0.0f;
    float Pi;
    public float yRangeCheck;
    public static bool invertedGravity;

    public AudioSource jumpAudioSource;
    public AudioSource smallJumpAudioSource;
    public AudioSource powerDown;
    public AudioSource mushroomSound;
    public AudioSource coinSound;
    public AudioSource extraLifeSound;

    Vector2 flipPosition = Vector2.zero;
    Rigidbody2D rigidbody2D;

    // Start is called before the first frame update
    void Start()
    {
        stopSendingMeOutOfBoundsGodDamnIt = transform.position;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        collider = GetComponent<CapsuleCollider2D>();

        marioController = GetComponent<MarioController>();
        marioMovement = GetComponent<MarioMovement>();
        marioState = GetComponent<MarioState>();
        rigidbody2D = GetComponent<Rigidbody2D>();

        // Movement properties
        marioMovement.MinWalkSpeed = MarioConstants.MinWalkSpeed;
        marioMovement.MaxWalkSpeed = MarioConstants.MaxWalkSpeed;
        marioMovement.Acceleration = MarioConstants.WalkAcceleration;
        marioMovement.Deceleration = MarioConstants.Deceleration;
        marioMovement.DecelerationSkid = MarioConstants.DecelerationSkid;
        yRangeCheck = -0.9f;
        invertedGravity = false;

        // Jump properties
        marioMovement.GravityScale = MarioConstants.GravityScale;
        marioMovement.AirControl = MarioConstants.AirControl;
        marioMovement.BounceForce = MarioConstants.BounceForce;
        marioMovement.JumpForce = MarioConstants.JumpForce;
        marioMovement.JumpMaxHoldTime = MarioConstants.JumpMaxHoldTimeWalking;

        // Delegates
        marioMovement.FallingDelegate = OnFalling;
        marioMovement.JumpedDelegate = OnJumped;
        marioMovement.JumpApexDelegate = OnJumpApex;
        marioMovement.JumpLandedDelegate = OnJumpLanded;
        setGravityPull(EMarioGravityPull.Down);
        Pi = 0.0f;

    }

    // Update is called once per frame
    //   private void OnDrawGizmos()
    //   {
    //       Gizmos.matrix = Matrix4x4.identity;
    //       Gizmos.color = Color.blue;
    //       Gizmos.DrawWireCube(MarioBoxCollider.bounds.center, MarioBoxCollider.bounds.extents * 2);
    //   }
    void Update()
    {
        UpdateAnimator();
        marioMovement.LocalTimeScale = Game.Instance.LocalTimeScale;
        eulerAngZ = transform.localEulerAngles.z;
        currentY = transform.position.y;

        Quaternion myRotation = transform.rotation;
        Vector2 myPosition = transform.position;
        Game.Instance.GravityUpdate(ref flipAnimationTime, ref shiftAnimationTime, ref Pi, ref flipPosition, ref myRotation, ref myPosition, GravityPull);
        transform.rotation = myRotation;
        transform.position = myPosition;

        preventionOfMarioFallingThroughTheGround += Time.deltaTime;
        if (preventionOfMarioFallingThroughTheGround < MarioConstants.StopKillingMe)
        {
            transform.position = stopSendingMeOutOfBoundsGodDamnIt;
        }
        // Ensure that the player isn't Dead
        if (marioState.State != EMarioState.Dead)
        {
            if (transformOrDamageAnimationIsRunning)
                return;

            // If Mario falls of the edge, he is no longer on the ground, the movement component 
            // catches this situation, update the IsOnGround value
            if (marioMovement.IsFalling() && marioState.IsOnGround)
                marioState.IsOnGround = false;

            // Handle the situation where Mario is Invincible, this 
            // occurs right after Mario takes damage
            if (marioState.IsInvincible)
            {
                marioState.InvincibilityTimer -= Time.deltaTime * Game.Instance.LocalTimeScale;

                if (marioState.InvincibilityTimer <= 0.0f)
                {
                    marioState.InvincibilityTimer = 0.0f;
                    gameObject.layer = LayerMask.NameToLayer("Mario");
                    spriteRenderer.enabled = true;
                }
                else
                {
                    damagedTimer -= Time.deltaTime * Game.Instance.LocalTimeScale;
                    if (damagedTimer <= 0.0f)
                    {
                        damagedTimer = MarioConstants.InvincibleVisibilityDuration;
                        spriteRenderer.enabled = !spriteRenderer.enabled;
                    }
                }
            }

            // Handle the situation where Mario is Running 
            if (marioState.IsRunning && marioMovement.IsMovementBlocked == false)
            {
                if (marioController.GetMoveValue() != 0.0f && marioState.IsOnGround)
                {
                    // Increment the segment timer
                    runningSegmentTimer += Time.deltaTime * Game.Instance.LocalTimeScale;

                    // Is the segment timer greater than the duration constant?
                    if (runningSegmentTimer > MarioConstants.RunSegmentIncrementDuration)
                    {
                        // Reset the segment timer and increment the running meter
                        runningSegmentTimer = 0.0f;
                        marioState.RunningMeter++;

                        // Cap the running meter to the max constant and update the flipbook so that Mario's arms are out
                        if (marioState.RunningMeter >= MarioConstants.MaxRunningMeter)
                        {
                            marioState.RunningMeter = MarioConstants.MaxRunningMeter;
                            UpdateAnimator();
                        }

                        // Set the jump max time to factor in the running meter, running faster means Mario jumps higher and thus farther
                        marioMovement.JumpMaxHoldTime = MarioConstants.JumpMaxHoldTimeRunning + MarioConstants.JumpIncreasePerSegment * (float)marioState.RunningMeter;

                        // Set character movement's max walk speed to factor in the running meter
                        marioMovement.MaxWalkSpeed = MarioConstants.MaxWalkSpeed + (marioState.RunningMeter * MarioConstants.RunSpeedPerSegment);

                        // Set the flipbook's playback rate based on the running meter
                        float playRate = 1.0f + marioState.RunningMeter * 0.75f;
                        animator.speed = playRate;
                    }
                }
            }
            else
            {
                // If there's still some running meter built up, but the player is 
                // not running, gradually decrease the running meter
                if (marioState.RunningMeter > 0)
                {
                    // Increment the segment timer
                    runningSegmentTimer += Time.deltaTime * Game.Instance.LocalTimeScale;

                    // Is the segment timer greater than the duration constant?
                    if (runningSegmentTimer > MarioConstants.RunSegmentDecrementDuration)
                    {
                        // Reset the segment timer and decrement the running meter
                        runningSegmentTimer = 0.0f;
                        marioState.RunningMeter--;

                        // Ensure the running meter doesn't go lower than zero
                        if (marioState.RunningMeter <= 0)
                        {
                            marioState.RunningMeter = 0;

                            // Reset the Jump max time and the character's max walk speed to the walking default
                            marioMovement.JumpMaxHoldTime = MarioConstants.JumpMaxHoldTimeWalking;
                            marioMovement.MaxWalkSpeed = MarioConstants.MaxWalkSpeed;

                            // Reset the flipbook's playback rate to 1.0f
                            animator.speed = 1.0f;
                        }
                    }
                    else
                    {
                        // Set the jump max time to factor in the running meter, running faster means Mario jumps higher and thus farther
                        marioMovement.JumpMaxHoldTime = MarioConstants.JumpMaxHoldTimeRunning + MarioConstants.JumpIncreasePerSegment * (float)marioState.RunningMeter;

                        // Set character movement's max walk speed to factor in the running meter
                        marioMovement.MaxWalkSpeed = MarioConstants.MaxWalkSpeed + (marioState.RunningMeter * MarioConstants.RunSpeedPerSegment);

                        // Set the flipbook's playback rate based on the running meter
                        float playRate = 1.0f + marioState.RunningMeter * 0.75f;
                        animator.speed = playRate;
                    }
                }
            }

            // Mario has fallen off the edge of the level and has died
            if (transform.position.y < GameConstants.DestroyActorAtY)
                MarioHasDied(false);
        }
    }
    public void ResetMario(Vector2 location)
    {
        gameObject.SetActive(true);

        //    Debug.Log("position = " + transform.position);
        //    Debug.Log("Gravity = " + GravityPull);

        rigidbody2D.constraints = RigidbodyConstraints2D.None;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
        transform.position = location;
        stopSendingMeOutOfBoundsGodDamnIt = location;

        currentDoor = null;

        if (marioState.State == EMarioState.Dead)
        {

            Vector3 scale = transform.localScale;
            scale.x = 1.0f;
            transform.localScale = scale;

            marioState.Direction = EMarioDirection.Right;
        }

        // Set the state back to Idle
        ApplyStateChange(EMarioState.Idle);

        // Clear the movement forces
        marioMovement.ClearAccumulatedForces();

    }

    public float getInvincibilityTimer()
    {
        return marioState.InvincibilityTimer;
    }
    public void setGravityPull(EMarioGravityPull g)
    {
        if ((flipAnimationTime > 0.0f || shiftAnimationTime > 0.0f) && marioMovement.Velocity.x < marioMovement.MaxWalkSpeed && marioMovement.Velocity.x > -marioMovement.MaxWalkSpeed)
        {
            return;
        }

        if (g == EMarioGravityPull.Down)
        {
            marioMovement.GravityScale = MarioConstants.GravityScale;
            marioMovement.AirControl = MarioConstants.AirControl;
            marioMovement.JumpForce = MarioConstants.JumpForce;
            spriteRenderer.flipX = false;
            yRangeCheck = -0.9f;
            invertedGravity = false;

        }
        else if (g == EMarioGravityPull.Up)
        {
            marioMovement.GravityScale = MarioConstants.GravityScale * -1;
            marioMovement.AirControl = MarioConstants.AirControl * -1;
            marioMovement.JumpForce = MarioConstants.JumpForce * -1;
            spriteRenderer.flipX = true;
            yRangeCheck = 0.9f;
            invertedGravity = true;

            Pi = 180.0f;
        }
        GravityPull = g;
        flipPosition = transform.position;

        shiftAnimationTime = MarioConstants.GravityShiftAnimationDuration;
        flipAnimationTime = MarioConstants.GravityFlipAnimationDuration;

    }

    public EMarioGravityPull getGravityPull()
    {
        return GravityPull;
    }
    public void Run()
    {
        marioState.IsRunning = true;

        // Reset the the Running segment timer to zero, this 
        // timer determines when to increase the running meter
        runningSegmentTimer = 0.0f;

        // Set the jump max time to the running constant
        marioMovement.JumpMaxHoldTime = MarioConstants.JumpMaxHoldTimeRunning;
    }

    public void StopRunning()
    {
        // Set the PlayerState's IsRunning flag to false
        marioState.IsRunning = false;

        // Reset the the Running segment timer to zero
        runningSegmentTimer = 0.0f;
    }

    public void Duck()
    {
        ApplyStateChange(EMarioState.Ducking);
    }

    public void StopDucking()
    {
        MarioController marioController = GetComponent<MarioController>();
        if (marioController)
        {
            if (marioController.GetMoveValue() == 0.0f)
                ApplyStateChange(EMarioState.Idle);
            else
                ApplyStateChange(EMarioState.Walking);
        }
    }

    public bool TryDoor()
    {
        if (currentDoor != null)
        {
            if (currentDoor.DoorAction() == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;


    }

    public void HandleDamage(bool forceDead = false)
    {
        if ((marioState.Form == EMarioForm.Small) || forceDead)
        {
            MarioHasDied(true);
        }
        else if (marioState.Form == EMarioForm.Super)
        {
            damagedTimer = MarioConstants.InvincibleVisibilityDuration;
            marioState.InvincibilityTimer = MarioConstants.InvincibleTime;
            gameObject.layer = LayerMask.NameToLayer("MarioInvincible");

            powerDown.Play();

            ApplyTransformChange(EMarioForm.Small);

        }
    }

    public void ApplyStateChange(EMarioState newState)
    {
        // Ensure the new mario state is different than the current state
        if (marioState.State == newState)
            return;

        // Assign the new state
        EMarioState oldState = marioState.State;
        marioState.State = newState;

        if (newState == EMarioState.Jumping)
        {
            marioMovement.CheckJumpApex = true;
        }

        // Handle the duck resize and reposition when mario is big
        if (marioState.Form == EMarioForm.Super)
        {
            if (newState == EMarioState.Ducking)
            {
                // Update the collider's size and offset
                collider.offset = new Vector2(-0.03f, 0.487f);
                collider.size = new Vector2(0.765f, 0.93f);
            }
            else
            {
                if (oldState == EMarioState.Ducking)
                {
                    // Update the collider's size and offset
                    collider.offset = new Vector2(-0.03f, 0.85f);
                    collider.size = new Vector2(0.765f, 1.66f);
                }
            }
        }

        // Lastly, update the animator
        UpdateAnimator();
    }

    public void ApplyTransformChange(EMarioForm newForm, bool noAnimation = false)
    {
        // Ensure the new mario form is different than the current form
        if (marioState.Form == newForm)
            return;

        // Assign the new form and then set the IsTransforming flag to true
        EMarioForm oldForm = marioState.Form;
        marioState.Form = newForm;

        if (noAnimation == false)
        {
            if (oldForm == EMarioForm.Small && newForm == EMarioForm.Super)
            {
                Game.Instance.PauseActors();

                transformOrDamageAnimationIsRunning = true;
                previousAnimatorSpeed = animator.speed;
                animator.speed = 1.0f;
                animator.Play("MarioTransform");

            }
            else if (oldForm == EMarioForm.Super && newForm == EMarioForm.Small)
            {
                transformOrDamageAnimationIsRunning = true;
                previousAnimatorSpeed = animator.speed;
                animator.speed = 1.0f;
                animator.Play("MarioDamage");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Enemy"))
        {
            EEnemyType enemyType = collider.gameObject.GetComponent<Enemy>().EnemyType;

            if (enemyType == EEnemyType.PiranhaPlant)
            {
                PiranhaPlant piranhaPlant = collider.gameObject.GetComponent<PiranhaPlant>();

                if (piranhaPlant.State != EPiranhaPlantState.Hiding)
                {
                    HandleDamage();
                }
            }
            else if (enemyType == EEnemyType.FirePiranha)
            {
                FirePiranha firePiranha = collider.gameObject.GetComponent<FirePiranha>();
                if (firePiranha.State != EFirePiranhaState.Hiding)
                {
                    HandleDamage();
                }
            }
        }
        else if (collider.gameObject.CompareTag("Pickup"))
        {
            EPickupType pickupType = collider.gameObject.GetComponent<Pickup>().PickupType;

            if (pickupType == EPickupType.Mushroom)
            {
                if (marioState.Form == EMarioForm.Small)
                    ApplyTransformChange(EMarioForm.Super);
                mushroomSound.Play();
            }
            else if (pickupType == EPickupType.Coin)
            {
                marioState.Coins++;
                coinSound.Play();
            }
            else if (pickupType == EPickupType._1UpMushroom)
            {
                marioState.Lives++;
                extraLifeSound.Play();
            }

            // Destroy the pickup gameObject
            Destroy(collider.gameObject);
        }
        else if (collider.gameObject.CompareTag("Door"))
        {
            currentDoor = collider.gameObject.GetComponent<Door>();
        }
        else if (collider.gameObject.CompareTag("Fireball"))
        {
            HandleDamage();
        }
        else if (collider.gameObject.CompareTag("Lava"))
        {
            HandleDamage(true);
        }
        else if (collider.gameObject.CompareTag("Spikes"))
        {
            HandleDamage();
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Door"))
        {
            currentDoor = null;
        }
    }

    private void MarioHasDied(bool spawnDeadMario)
    {
        preventionOfMarioFallingThroughTheGround = 0.0f;
        // Ensure that mario isn't dead
        if (marioState.State != EMarioState.Dead)
        {
            if (marioState.Form == EMarioForm.Super)
                ApplyTransformChange(EMarioForm.Small, true);

            // Set the state change to Dead
            ApplyStateChange(EMarioState.Dead);
            marioMovement.ClearAccumulatedForces();
            rigidbody2D.velocity = Vector3.zero;
            rigidbody2D.constraints = RigidbodyConstraints2D.FreezePosition;
            // Deactivate the gameObject
            if (GravityPull == EMarioGravityPull.Up) // This is ugly, but if I call the function there's a chance it might fail so I'm doing this as an alternative.
            {
                GravityPull = EMarioGravityPull.Down;
                marioMovement.GravityScale = MarioConstants.GravityScale;
                marioMovement.AirControl = MarioConstants.AirControl;
                marioMovement.JumpForce = MarioConstants.JumpForce;
                spriteRenderer.flipX = false;
                flipPosition = transform.position;
                shiftAnimationTime = MarioConstants.GravityShiftAnimationDuration;
                flipAnimationTime = MarioConstants.GravityFlipAnimationDuration;
                invertedGravity = false;
                yRangeCheck = -0.9f;

            }
            gameObject.SetActive(false);

            // Spawn the Dead mario
            Game.Instance.MarioHasDied(spawnDeadMario);
        }
    }

    private void OnFalling()
    {
        marioState.IsOnGround = false;
        ApplyStateChange(EMarioState.Falling);
    }

    private void OnJumped()
    {
        if (marioState.Form == EMarioForm.Super)
        {
            jumpAudioSource.Play();
        }
        else if (marioState.Form == EMarioForm.Small)
        {
            smallJumpAudioSource.Play();
        }

        marioState.IsOnGround = false;
        ApplyStateChange(EMarioState.Jumping);
    }

    private void OnJumpApex()
    {
        if (marioState.IsOnGround == false)
            ApplyStateChange(EMarioState.Falling);
    }

    private void OnJumpLanded()
    {
        marioState.IsOnGround = true;

        if (marioController.IsDuckPressed())
        {
            ApplyStateChange(EMarioState.Ducking);
        }
        else
        {
            if (marioController.GetMoveValue() == 0.0f)
            {
                ApplyStateChange(EMarioState.Idle);
            }
            else
            {
                ApplyStateChange(EMarioState.Walking);
            }
        }
    }

    private void UpdateAnimator()
    {
        // Don't update the animator if mario is transforming or damaged
        if (transformOrDamageAnimationIsRunning)
            return;

        if (marioState.Form == EMarioForm.Small)
        {
            if (marioState.State == EMarioState.Idle || marioState.State == EMarioState.Ducking)
            {
                animator.Play("MarioSmallIdle");
            }
            else if (marioState.State == EMarioState.Walking)
            {
                if (marioMovement.IsSkidding() == false)
                {
                    if (marioState.IsRunning && marioState.RunningMeter == MarioConstants.MaxRunningMeter)
                    {
                        animator.Play("MarioSmallRun");
                    }
                    else
                    {
                        animator.Play("MarioSmallWalk");
                    }
                }
                else
                {
                    animator.Play("MarioSmallTurn");
                }
            }
            else if (marioState.State == EMarioState.Jumping || marioState.State == EMarioState.Falling)
            {
                if (marioState.IsRunning && marioState.RunningMeter == MarioConstants.MaxRunningMeter)
                {
                    animator.Play("MarioSmallRunJump");
                }
                else
                {
                    animator.Play("MarioSmallJump");
                }
            }
        }
        else if (marioState.Form == EMarioForm.Super)
        {
            if (marioState.State == EMarioState.Idle)
            {
                animator.Play("MarioSuperIdle");
            }
            else if (marioState.State == EMarioState.Walking)
            {
                if (marioMovement.IsSkidding() == false)
                {
                    if (marioState.IsRunning && marioState.RunningMeter == MarioConstants.MaxRunningMeter)
                    {
                        animator.Play("MarioSuperRun");
                    }
                    else
                    {
                        animator.Play("MarioSuperWalk");
                    }
                }
                else
                {
                    animator.Play("MarioSuperTurn");
                }
            }
            else if (marioState.State == EMarioState.Jumping)
            {
                if (marioState.IsRunning && marioState.RunningMeter == MarioConstants.MaxRunningMeter)
                {
                    animator.Play("MarioSuperRunJump");
                }
                else
                {
                    animator.Play("MarioSuperJump");
                }
            }
            else if (marioState.State == EMarioState.Falling)
            {
                if (marioState.IsRunning && marioState.RunningMeter == MarioConstants.MaxRunningMeter)
                {
                    animator.Play("MarioSuperRunJump");
                }
                else
                {
                    animator.Play("MarioSuperJumpApex");
                }
            }
            else if (marioState.State == EMarioState.Ducking)
            {
                animator.Play("MarioSuperDuck");
            }
        }
    }

    private void OnTransformAnimationFinished()
    {
        Game.Instance.UnpauseActors();

        transformOrDamageAnimationIsRunning = false;
        animator.speed = previousAnimatorSpeed;
        previousAnimatorSpeed = 1.0f;

        UpdateAnimator();

        // Update the collider's size and offset
        collider.offset = new Vector2(-0.03f, 0.85f);
        collider.size = new Vector2(0.765f, 1.66f);
    }

    private void OnDamageAnimationFinished()
    {
        transformOrDamageAnimationIsRunning = false;
        animator.speed = previousAnimatorSpeed;
        previousAnimatorSpeed = 1.0f;

        UpdateAnimator();

        // Update the collider's size and offset
        collider.offset = new Vector2(-0.03f, 0.487f);
        collider.size = new Vector2(0.765f, 0.93f);
    }
}
