using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EGoombaState : byte
{
    Unknown,
    Walking,
    Squished
}

public enum EGoombaInitialDirection : byte
{
    Random,
    Left,
    Right
}


public class Goomba : Enemy
{
    public BoxCollider2D primaryCollider;
    public BoxCollider2D frontTrigger;
    public BoxCollider2D backTrigger;
    public EGoombaInitialDirection initialDirection = EGoombaInitialDirection.Random;

    private new Rigidbody2D rigidbody;
    protected Animator animator;

    private EGoombaState state = EGoombaState.Unknown;
    private float squishedDuration = 0.0f;
    private Vector2 velocity = Vector2.zero;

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
        enemyType = EEnemyType.Goomba;

        // Set the state to walking
        SetState(EGoombaState.Walking);
        GravityPull = EMarioGravityPull.Down;
    }

    // Update is called once per frame
    void Update()
    {
        if (state == EGoombaState.Squished)
        {
            if (squishedDuration > 0.0f)
            {
                squishedDuration -= Time.deltaTime * Game.Instance.LocalTimeScale;

                if (squishedDuration < 0.0f)
                {
                    squishedDuration = 0.0f;
                    Destroy(gameObject);
                }
            }
        }
        myRotation = transform.rotation;
        myPosition = transform.position;
        Game.Instance.GravityUpdate(ref flipAnimationTime, ref shiftAnimationTime, ref Pi, ref flipPosition, ref myRotation, ref myPosition, GravityPull);
        transform.rotation = myRotation;
        transform.position = myPosition;
    }

    private void FixedUpdate()
    {
        if (state == EGoombaState.Walking)
        {
            Vector2 location = rigidbody.position;
            location += velocity * Time.deltaTime * Game.Instance.LocalTimeScale;
            rigidbody.position = location;
        }
    }

    public void SetState(EGoombaState newState)
    {
        if (state != newState)
        {
            state = newState;

            if (state == EGoombaState.Walking)
            {
                rigidbody.bodyType = RigidbodyType2D.Dynamic;
                primaryCollider.isTrigger = false;
                ApplyInitialVelocity();
            }
            else if (state == EGoombaState.Squished)
            {
                squishedDuration = EnemyConstants.GoombaSquishedDuration;
                rigidbody.bodyType = RigidbodyType2D.Static;
                primaryCollider.isTrigger = true;
            }

            UpdateAnimator();
        }
    }

    private void UpdateAnimator()
    {
        if (state == EGoombaState.Walking)
        {
            animator.Play("GoombaWalk");
        }
        else if (state == EGoombaState.Squished)
        {
            animator.Play("GoombaSquished");
        }
    }

    private void ApplyInitialVelocity()
    {
        if (initialDirection == EGoombaInitialDirection.Random)
        {
            int index = UnityEngine.Random.Range(0, 10) % 2;
            float[] speeds = { EnemyConstants.GoombaSpeed, -EnemyConstants.GoombaSpeed };
            velocity.x = speeds[index];
        }
        else if (initialDirection == EGoombaInitialDirection.Right)
        {
            velocity.x = EnemyConstants.GoombaSpeed;
        }
        else if (initialDirection == EGoombaInitialDirection.Left)
        {
            velocity.x = -EnemyConstants.GoombaSpeed;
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

                // Ensure the Goomba's state is walking
                if (state == EGoombaState.Walking)
                {
                    if (normal.x <= -0.8f || normal.x >= 0.8f)
                    {
                        // Goomba collided with Mario on the side
                        mario.HandleDamage();
                    }
                    else if (normal.y >= 0.7f && GravityPull == EMarioGravityPull.Down || normal.y <= - 0.7f && GravityPull == EMarioGravityPull.Up)
                    {
                        // Goomba landed on Mario
                        mario.HandleDamage();
                    }
                    else if (normal.y <= -0.7f && GravityPull == EMarioGravityPull.Down || normal.y >= 0.7f && GravityPull == EMarioGravityPull.Up)
                    {
                        // Mario landed on the Goomba, make Mario bounce off the enemy
                        MarioMovement marioMovement = collision.gameObject.GetComponent<MarioMovement>();
                        marioMovement.ApplyBounce();

                        SetState(EGoombaState.Squished);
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
            // The Goomba collided with the World
            flipMovementDirection = true;
        }
        else if (other.gameObject.CompareTag("Enemy"))
        {
            // The Goomba collided with another Enemy
            EEnemyType enemyType = other.gameObject.GetComponent<Enemy>().EnemyType;

            if (enemyType == EEnemyType.Goomba)
            {
                flipMovementDirection = true;
            }
        }
        else if (other.gameObject.CompareTag("Pickup"))
        {


            flipMovementDirection = true;

        }

        // DO we need to flip the Goomba's direction
        if (flipMovementDirection)
        {
            if (shiftAnimationTime > 0.0f || flipAnimationTime > 0.0f)
            {
                return;
            }
            // Get the Goomba's overlapping collider
            ContactFilter2D filter = new ContactFilter2D().NoFilter();
            List<Collider2D> results = new List<Collider2D>();
            other.OverlapCollider(filter, results);

            // Set the Goomba's velocity based on which collider was triggered 
            if (results.Contains(frontTrigger))
            {
                if (GravityPull == EMarioGravityPull.Down)
                {
                    velocity.x = -EnemyConstants.GoombaSpeed;
                }
                else if (GravityPull == EMarioGravityPull.Up)
                {
                    velocity.x = EnemyConstants.GoombaSpeed;
                }
            }
            else if (results.Contains(backTrigger))
            {
                if (GravityPull == EMarioGravityPull.Down)
                {
                    velocity.x = EnemyConstants.GoombaSpeed;
                }
                else if (GravityPull == EMarioGravityPull.Up)
                {
                    velocity.x = -EnemyConstants.GoombaSpeed;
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
