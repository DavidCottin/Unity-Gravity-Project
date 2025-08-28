using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MovingUpwardsGravity : MonoBehaviour
{
    public enum Direction : byte
    {
        Right, Left, Up, Down
    }
    public float rightDisplacement;
    public float downDisplacement;
    public float leftDisplacement;
    public float upDisplacement;
    public Direction initialDirection;
    private Direction currentDirection;
    private float animationTimer;
    private float delayTimer;
    private Vector2 nextLocationVector;
    private Vector2 previousLocation;
    protected Mario mario;
    bool touchingMario;
    public float initialDistanceTravelled;
    // Start is called before the first frame update
    void Start()
    {
        currentDirection = initialDirection;
        delayTimer = 0.0f;
        setAnimationTimer();
        calculateNewLocation(currentDirection);
        mario = FindObjectOfType<Mario>();
    }

    // My original plan with this class and MovingDownwardsGravity was to have them each inherit from GravityDown and GravityUp.
    // for some reason however, they were unable to retrieve Mario's component despite it being set to being protected, or call the base class
    // functions despite using base. (etc) for onTriggerEnter2D and onTriggerExit2D. I would like to know why these didn't work, if you happen to know.
    // I could not find any meaninful answers on the internet.
    // Update is called once per frame
    void Update()
    {
        animationTimer -= Time.deltaTime * Game.Instance.LocalTimeScale;
        if (currentDirection == Direction.Left)
        {
            lerpToNewLocation(leftDisplacement);
        }
        else if (currentDirection == Direction.Right)
        {
            lerpToNewLocation(rightDisplacement);
        }
        else if (currentDirection == Direction.Up)
        {
            lerpToNewLocation(upDisplacement);
        }
        else if (currentDirection == Direction.Down)
        {
            lerpToNewLocation(downDisplacement);
        }

        if (animationTimer <= 0.0f)
        {
            delayTimer += Time.deltaTime;
            if (delayTimer > GameConstants.gravityWaitTime)
            {
                delayTimer = 0.0f;
                if (currentDirection == Direction.Right)
                {
                    currentDirection = Direction.Down;
                }
                else if (currentDirection == Direction.Down)
                {
                    currentDirection = Direction.Left;
                }
                else if (currentDirection == Direction.Left)
                {
                    currentDirection = Direction.Up;
                }
                else if (currentDirection == Direction.Up)
                {
                    currentDirection = currentDirection = Direction.Right;
                }
                setAnimationTimer();
                calculateNewLocation(currentDirection);
            }
        }
        if (mario.getGravityPull() != EMarioGravityPull.Up && touchingMario)
        {
            mario.setGravityPull(EMarioGravityPull.Up);
            BreakableBlock.gravityPull = EMarioGravityPull.Up;
        }
    }

    void setAnimationTimer()
    {
        if (currentDirection == Direction.Right)
        {
            animationTimer = rightDisplacement;
        }
        else if (currentDirection == Direction.Left)
        {
            animationTimer = leftDisplacement;
        }
        else if (currentDirection == Direction.Up)
        {
            animationTimer = upDisplacement;
        }
        else if (currentDirection == Direction.Down)
        {
            animationTimer = downDisplacement;
        }
        animationTimer -= initialDistanceTravelled;

    }

    void lerpToNewLocation(float displacement)
    {
        float pct = 1.0f - (animationTimer / displacement);
        float locationX = Mathf.Lerp(previousLocation.x, nextLocationVector.x, pct);
        float locationY = Mathf.Lerp(previousLocation.y, nextLocationVector.y, pct);
        transform.position = new Vector2(locationX, locationY);
    }

    void calculateNewLocation(Direction nextLocation)
    {
        previousLocation = transform.position;
        nextLocationVector = transform.position;

        if (nextLocation == Direction.Right)
        {
            nextLocationVector.x += rightDisplacement - initialDistanceTravelled;
        }
        else if (nextLocation == Direction.Left)
        {
            nextLocationVector.x -= (leftDisplacement - initialDistanceTravelled);
        }
        else if (nextLocation == Direction.Up)
        {
            nextLocationVector.y += upDisplacement - initialDistanceTravelled;
        }
        else if (nextLocation == Direction.Down)
        {
            nextLocationVector.y -= (downDisplacement - initialDistanceTravelled);
        }
        initialDistanceTravelled = 0.0f;
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Mario"))
        {
            touchingMario = true;
        }
        else if (other.gameObject.CompareTag("Enemy"))
        {
            EEnemyType enemyType = other.gameObject.GetComponent<Enemy>().EnemyType;
            if (enemyType == EEnemyType.Goomba)
            {
                Goomba goomba = other.gameObject.GetComponent<Goomba>();
                if (goomba.getGravityPull() != EMarioGravityPull.Up)
                {
                    goomba.setGravityPull(EMarioGravityPull.Up);
                }
            }
            else if (enemyType == EEnemyType.Thwomp)
            {
                Thwomp thwomp = other.gameObject.GetComponent<Thwomp>();
                if (thwomp.getGravityPull() != EMarioGravityPull.Up && !thwomp.touchingGround)
                {
                    thwomp.setGravityPull(EMarioGravityPull.Up);
                    thwomp.SetState(Thwomp.ThwompState.Sleeping);
                    thwomp.setNewPosition(thwomp.transform.position);
                }
            }
        }
        else if (other.gameObject.CompareTag("Pickup"))
        {
            EPickupType pickupType = other.gameObject.GetComponent<Pickup>().PickupType;

            if (pickupType == EPickupType.Mushroom)
            {
                MushroomPickup mushroomPickup = other.gameObject.GetComponent<MushroomPickup>();
                if (mushroomPickup.getGravityPull() != EMarioGravityPull.Up)
                {
                    mushroomPickup.setGravityPull(EMarioGravityPull.Up);
                }
            }

            else if (pickupType == EPickupType._1UpMushroom)
            {
                ExtraLifeMushroom mushroomPickup = other.gameObject.GetComponent<ExtraLifeMushroom>();
                if (mushroomPickup.getGravityPull() != EMarioGravityPull.Up)
                {
                    mushroomPickup.setGravityPull(EMarioGravityPull.Up);
                }
            }
        }

        else if (other.gameObject.CompareTag("ItemBox"))
        {
            ItemBox itemBox = other.gameObject.GetComponent<ItemBox>();
            if (itemBox.getGravityPull() != EMarioGravityPull.Up)
            {
                itemBox.setGravityPull(EMarioGravityPull.Up);
            }
        }
    }
        protected void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Mario"))
            {
                touchingMario = false;
            }
        }

    }