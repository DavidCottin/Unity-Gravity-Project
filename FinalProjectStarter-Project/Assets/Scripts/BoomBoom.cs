using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using static UnityEditor.FilePathAttribute;

public enum EBoomBoomState : byte
{
    Inactive,
    RunningAround,
    PreparingToJump,
    Jumping,
    Hiding,
    Squished,
    DyingAnimation,
    Dead,
    PokingOutOfShell
}

public enum EBoomBoomDirection : byte
{
    Left,
    Right
}


public class BoomBoom : Enemy
{
    public BoxCollider2D primaryCollider;
    public BoxCollider2D frontTrigger;
    public BoxCollider2D backTrigger;
    public EGoombaInitialDirection initialDirection = EGoombaInitialDirection.Random;

    private new Rigidbody2D rigidbody;
    protected Animator animator;

    private EBoomBoomState state = EBoomBoomState.Inactive;
    private float squishedDuration = 0.0f;
    private float deathHoldTimer;
    private Vector2 velocity = Vector2.zero;
    private int BoomBoomHP = EnemyConstants.BoomBoomMaxHP;
    private Mario mario;

    // Movement Data Members
    private float erraticMovementTimer;
    private float maxTimeBeforeChangingDirection;
    private float timeBeforeJumping;
    private float timeBeforeWakingUp;
    private float speed;
    private int numberOfTimesDirectionHasChanged;
    private int totalNumberOfAllowedDirectionChanges;

    // Gravity Data members
    private EMarioGravityPull GravityPull;
    float eulerAngZ = 0.0f;
    float currentY;
    float shiftAnimationTime = 0.0f;
    float flipAnimationTime = 0.0f;
    float Pi;
    Vector2 flipPosition = Vector2.zero;
    Quaternion myRotation;
    Vector2 myPosition;


    // Start is called before the first frame update
    void Start()
    {
        // Get the rigidbody and animator components
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Set the enemy type
        enemyType = EEnemyType.Boss;

        // Set the state to Inactive
        SetState(EBoomBoomState.Inactive);
        GravityPull = EMarioGravityPull.Down;
        mario = FindObjectOfType<Mario>();
        SetMovementForThisRound();
        timeBeforeJumping = 0.0f;
        timeBeforeWakingUp = EnemyConstants.BoomBoomHidingDuration;
        speed = EnemyConstants.BoomBoomSpeed;
        deathHoldTimer = EnemyConstants.BoomBoomDeathAnimationDuration;
    }

    // Update is called once per frame
    void Update()
    {
        if (state == EBoomBoomState.Squished)
        {
            if (squishedDuration > 0.0f)
            {
                squishedDuration -= Time.deltaTime * Game.Instance.LocalTimeScale;

                if (squishedDuration < 0.0f)
                {
                    squishedDuration = 0.0f;
                    BoomBoomHP -= 1;
                    if (BoomBoomHP > 0)
                    {
                        SetState(EBoomBoomState.Hiding);
                        if (BoomBoomHP == 1)
                        {
                            speed *= 1.5f;
                        }
                    }
                    else
                    {
                        SetState(EBoomBoomState.DyingAnimation);
                    }
                }
            }
        }

        myRotation = transform.rotation;
        myPosition = transform.position;
        Game.Instance.GravityUpdate(ref flipAnimationTime, ref shiftAnimationTime, ref Pi, ref flipPosition, ref myRotation, ref myPosition, GravityPull);
        transform.rotation = myRotation;
        transform.position = myPosition;

        if (Mathf.Abs(mario.transform.position.x - transform.position.x) <= 10.0f && state == EBoomBoomState.Inactive)
        {
            SetState(EBoomBoomState.Hiding);
        }
        else if (state == EBoomBoomState.Hiding)
        {
            timeBeforeWakingUp -= Time.deltaTime * Game.Instance.LocalTimeScale;
            if (timeBeforeWakingUp < 0.0f)
            {
                timeBeforeWakingUp = 0.0f;
                SetState(EBoomBoomState.RunningAround);
            }
        }
        else if (state == EBoomBoomState.RunningAround)
        {
            erraticMovementTimer += Time.deltaTime * Game.Instance.LocalTimeScale;
            if (erraticMovementTimer > maxTimeBeforeChangingDirection)
            {
                erraticMovementTimer = 0.0f;
                maxTimeBeforeChangingDirection = (float)UnityEngine.Random.Range(0.0f, EnemyConstants.BoomBoomLongestStraightMax) / 10.0f;
                velocity.x *= -1;
                numberOfTimesDirectionHasChanged += 1;
                if (numberOfTimesDirectionHasChanged > totalNumberOfAllowedDirectionChanges)
                {
                    SetState(EBoomBoomState.PreparingToJump);
                }
            }
        }
        else if (state == EBoomBoomState.PreparingToJump)
        {
            timeBeforeJumping += Time.deltaTime * Game.Instance.LocalTimeScale;
            if (timeBeforeJumping > EnemyConstants.BoomBoomMaxHoldTime)
            {
                timeBeforeJumping = 0.0f;
                SetState(EBoomBoomState.Jumping);
            }
        }
        else if (state == EBoomBoomState.DyingAnimation)
        {
            deathHoldTimer -= Time.deltaTime * Game.Instance.LocalTimeScale;
            if (deathHoldTimer < 0.0f)
            {
                Vector2 location = transform.position;
                deathHoldTimer = EnemyConstants.BoomBoomDeathAnimationDuration/2;
                animator.Play("BoomBoomExplosion");
                state = EBoomBoomState.Dead;
                const int numStars = 5;

                for (int i = 0; i < numStars; i++)
                {
                    Game.Instance.SpawnFlyingStars(location, GameConstants.StarImpulses[i]);
                }
                if (GravityPull == EMarioGravityPull.Up)
                {
                    location.y -= 1.0f;
                }
                Game.Instance.SpawnQuestionMarkBall(location);

            }
        }
        else if (state == EBoomBoomState.Dead)
        {
            deathHoldTimer -= Time.deltaTime * Game.Instance.LocalTimeScale;
            if (deathHoldTimer < 0.0f)
            {
                Destroy(gameObject);
            }
        }
    }

    private void FixedUpdate()
    {
        if (state == EBoomBoomState.RunningAround || state == EBoomBoomState.Jumping)
        {
            Vector2 location = rigidbody.position;
            location += velocity * Time.deltaTime * Game.Instance.LocalTimeScale;
            rigidbody.position = location;
        }
    }

    private void SetMovementForThisRound()
    {
        erraticMovementTimer = 0.0f;
        maxTimeBeforeChangingDirection = (float)UnityEngine.Random.Range(0.0f, EnemyConstants.BoomBoomLongestStraightMax) / 10.0f;
        numberOfTimesDirectionHasChanged = 0;
        totalNumberOfAllowedDirectionChanges = UnityEngine.Random.Range(3, 8);
    }

    public void SetState(EBoomBoomState newState)
    {
        if (state != newState)
        {
            state = newState;

            if (state == EBoomBoomState.RunningAround)
            {
                rigidbody.bodyType = RigidbodyType2D.Dynamic;
                primaryCollider.isTrigger = false;
                ApplyInitialVelocity();
            }
            else if (state == EBoomBoomState.Squished || state == EBoomBoomState.DyingAnimation)
            {
                squishedDuration = EnemyConstants.GoombaSquishedDuration;
                rigidbody.bodyType = RigidbodyType2D.Static;
                primaryCollider.isTrigger = true;
            }
            else if (state == EBoomBoomState.PreparingToJump)
            {
                timeBeforeJumping = 0.0f;
            }
            else if (state == EBoomBoomState.Jumping)
            {
                if (UnityEngine.Random.Range(0, 1) == 1)
                {
                    velocity.x *= -1;
                }
                if (GravityPull == EMarioGravityPull.Down)
                {
                    rigidbody.AddForce(new Vector2(velocity.x, EnemyConstants.BoomBoomJumpHeight), ForceMode2D.Impulse);
                }
                else if (GravityPull == EMarioGravityPull.Up)
                {
                    rigidbody.AddForce(new Vector2(velocity.x, -EnemyConstants.BoomBoomJumpHeight), ForceMode2D.Impulse);
                }
            }

            UpdateAnimator();
        }
    }

    private void UpdateAnimator()
    {
        if (state == EBoomBoomState.Inactive || state == EBoomBoomState.Hiding)
        {
            animator.Play("BoomBoomInactive");
            timeBeforeWakingUp = EnemyConstants.BoomBoomHidingDuration;
        }
        else if (state == EBoomBoomState.RunningAround || state == EBoomBoomState.PreparingToJump || state == EBoomBoomState.Jumping)
        {
            animator.Play("BoomBoomRun");
        }
        else if (state == EBoomBoomState.DyingAnimation)
        {
            animator.Play("BoomBoomDead");
        }
        else if (state == EBoomBoomState.Squished)
        {
            animator.Play("BoomBoomHurt");
        }
    }

    private void ApplyInitialVelocity()
    {
        if (initialDirection == EGoombaInitialDirection.Random)
        {
            int index = UnityEngine.Random.Range(0, 10) % 2;
            float[] speeds = { speed, -speed };
            velocity.x = speeds[index];
        }
        else if (initialDirection == EGoombaInitialDirection.Right)
        {
            velocity.x = speed;
        }
        else if (initialDirection == EGoombaInitialDirection.Left)
        {
            velocity.x = -speed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Is the Goomba colliding with the Mario GameObject?
        if (collision.gameObject.CompareTag("Mario"))
        {
            // Get the Mario component from the GameObject
            Mario mario = collision.gameObject.GetComponent<Mario>();

            // Check if there's a contact object, in the contacts array
            if (collision.contacts.Length > 0)
            {
                // Get the normal from the first contact object
                Vector2 normal = collision.contacts[0].normal;

                // Ensure BoomBoom is in a hitable state.
                if (state == EBoomBoomState.RunningAround || state == EBoomBoomState.PreparingToJump || state == EBoomBoomState.Jumping || state == EBoomBoomState.Hiding)
                {
                    if (normal.x <= -0.8f || normal.x >= 0.8f)
                    {
                        // BoomBoom collided with Mario on the side
                        if (!(mario.getInvincibilityTimer() > 0))
                        {
                            mario.HandleDamage();
                        }
                    }
                    else if (normal.y >= 0.7f && GravityPull == EMarioGravityPull.Down || normal.y <= -0.7f && GravityPull == EMarioGravityPull.Up)
                    {
                        // BoomBoom landed on Mario
                        if (!(mario.getInvincibilityTimer() > 0))
                        {
                            mario.HandleDamage();
                        }
                    }
                    else if (normal.y <= -0.7f && GravityPull == EMarioGravityPull.Down || normal.y >= 0.7f && GravityPull == EMarioGravityPull.Up)
                    {
                        // Mario landed on BoomBoom, make Mario bounce off the enemy, if he is not hiding. Otherwise, hurt Mario.
                        if (state != EBoomBoomState.Hiding)
                        {
                            MarioMovement marioMovement = collision.gameObject.GetComponent<MarioMovement>();
                            marioMovement.ApplyBounce();
                            SetState(EBoomBoomState.Squished);
                        }
                        else
                        {
                            if (!(mario.getInvincibilityTimer() > 0))
                            {
                                mario.HandleDamage();
                            }
                        }
                    }
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        bool flipMovementDirection = false;

        if (other.gameObject.CompareTag("World"))
        {
            // BoomBoom collided with the World
            flipMovementDirection = true;
            if (state == EBoomBoomState.Jumping)
            {
                SetState(EBoomBoomState.RunningAround);
                SetMovementForThisRound();
            }
        }

        // DO we need to flip BoomBoom's direction
        if (flipMovementDirection)
        {
            if (shiftAnimationTime > 0.0f || flipAnimationTime > 0.0f)
            {
                return;
            }
            // Get BoomBoom's overlapping collider
            ContactFilter2D filter = new ContactFilter2D().NoFilter();
            List<Collider2D> results = new List<Collider2D>();
            other.OverlapCollider(filter, results);

            // Set BoomBoom's velocity based on which collider was triggered 
            if (results.Contains(frontTrigger))
            {
                if (GravityPull == EMarioGravityPull.Down)
                {
                    velocity.x = -speed;
                }
                else if (GravityPull == EMarioGravityPull.Up)
                {
                    velocity.x = speed;
                }
            }
            else if (results.Contains(backTrigger))
            {
                if (GravityPull == EMarioGravityPull.Down)
                {
                    velocity.x = speed;
                }
                else if (GravityPull == EMarioGravityPull.Up)
                {
                    velocity.x = -speed;
                }
            }
        }
    }
    public void setGravityPull(EMarioGravityPull g)
    {
        if (flipAnimationTime > 0.0f || shiftAnimationTime > 0.0f)
        {
            return;
        }
        if (g == EMarioGravityPull.Down)
        {
            spriteRenderer.flipX = false;
            GetComponent<Rigidbody2D>().gravityScale = 1;

        }
        else if (g == EMarioGravityPull.Up)
        {
            spriteRenderer.flipX = true;

            Pi = 180.0f;
            GetComponent<Rigidbody2D>().gravityScale = -1;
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
}
