using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.FilePathAttribute;

public class Thwomp : Enemy
{
    public enum ThwompState : byte
    {
        Sleeping,
        Angry,
        Rising
    }
    // Gravity Data Members

    public EMarioGravityPull GravityPull;
    float eulerAngZ = 0.0f;
    float currentY;
    float shiftAnimationTime = 0.0f;
    float flipAnimationTime = 0.0f;
    float Pi;
    Vector2 flipPosition = Vector2.zero;
    Quaternion myRotation;
    Vector2 myPosition;
    public bool impactedByChangingGravity;
    public bool touchingGround;


    private Vector2 initialPosition;
    private Vector2 velocity = Vector2.zero;
    ThwompState state;
    float ThwompWaitTime;
    // Start is called before the first frame update
    void Start()
    {
         initialPosition = transform.position;
         state = ThwompState.Sleeping;
        ThwompWaitTime = 0.0f;
        enemyType = EEnemyType.Thwomp;
        touchingGround = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (state == ThwompState.Sleeping)
        {
            Vector2 marioLocation = Game.Instance.MarioGameObject.transform.position;
            Vector2 ThwompLocation = transform.position;
            // Checks if Mario is directly under the thwomp. Thwomp range can be increased if you'd like a more lenient range of slamming distance.
            if (ThwompLocation.y > marioLocation.y && Mathf.Abs(ThwompLocation.x - marioLocation.x) <= EnemyConstants.ThwompRange && GravityPull == EMarioGravityPull.Down
            || (ThwompLocation.y < marioLocation.y && Mathf.Abs(ThwompLocation.x - marioLocation.x) <= EnemyConstants.ThwompRange && GravityPull == EMarioGravityPull.Up)) 
            {
                SetState(ThwompState.Angry);
                ThwompWaitTime = 0.0f;
            }
            else if (touchingGround)
            {
                if (GravityPull == EMarioGravityPull.Down)
                {
                    ThwompLocation.y -= 0.01f;
                    setNewPosition(ThwompLocation);
                }
                else if (GravityPull == EMarioGravityPull.Up)
                {
                    ThwompLocation.y += 0.01f;
                    setNewPosition(ThwompLocation);
                }
                transform.position = ThwompLocation;
            }
        }
        else if (state == ThwompState.Angry || (state == ThwompState.Rising && ThwompWaitTime > EnemyConstants.ThwompWaitTime))
        {
            Vector2 location = transform.position;
            location += velocity * Time.deltaTime * Game.Instance.LocalTimeScale;
            transform.position = location;
        }
        if (state == ThwompState.Rising)
        {
            Vector2 location = transform.position;
            ThwompWaitTime += Time.deltaTime;
            if (location.y > initialPosition.y && GravityPull == EMarioGravityPull.Down) // we use a nested if statement here to make editing this code later easier if we want to implement gravity on thwomps.
            {
                SetState(ThwompState.Sleeping);
            }
            else if (location.y < initialPosition.y && GravityPull == EMarioGravityPull.Up)
            {
                SetState(ThwompState.Sleeping);
            }
        }
        if (impactedByChangingGravity)
        {
            Quaternion myRotation = transform.rotation;
            Vector2 myPosition = transform.position;
            Game.Instance.GravityUpdate(ref flipAnimationTime, ref shiftAnimationTime, ref Pi, ref flipPosition, ref myRotation, ref myPosition, GravityPull);
            transform.rotation = myRotation;
            transform.position = myPosition;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // refer to goomba, check for tags against Mario or World to determine when the state should be updated to rising.
        if (other.gameObject.CompareTag("World") || other.gameObject.CompareTag("Lava") && state == ThwompState.Angry)
        {
            SetState(ThwompState.Rising);
            touchingGround = true;
        }
        else if (other.gameObject.CompareTag("Mario"))
        {
            Mario mario = other.gameObject.GetComponent<Mario>();
            if (!(mario.getInvincibilityTimer() > 0))
            {
                mario.HandleDamage();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("World"))
        {
            SetState(ThwompState.Rising);
            touchingGround = false;
        }
    }
    public void SetState(ThwompState newState)
    {
        if (state != newState)
        {
            state = newState;
            if (state == ThwompState.Angry)
            {
                if (GravityPull == EMarioGravityPull.Down)
                {
                    velocity.y = EnemyConstants.ThwompAngrySpeed;
                }
                else if (GravityPull == EMarioGravityPull.Up)
                {
                    velocity.y = EnemyConstants.ThwompAngrySpeed * -1;
                }
            }
            else if (state == ThwompState.Rising)
            {
                if (GravityPull == EMarioGravityPull.Down)
                {
                    velocity.y = EnemyConstants.ThwompRisingSpeed;
                }
                else if (GravityPull == EMarioGravityPull.Up)
                {
                    velocity.y = EnemyConstants.ThwompRisingSpeed * -1;
                }
            }   
            else if (state == ThwompState.Sleeping)
            {
                velocity.y = 0.0f;
            }
        }
    }

    public void setNewPosition(Vector2 position)
    {
        initialPosition = position;
    }

    public void setGravityPull(EMarioGravityPull g)
    {

        if (g == EMarioGravityPull.Up)
        {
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
}
