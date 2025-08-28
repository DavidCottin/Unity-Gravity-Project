using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Podoboo : MonoBehaviour
{
    public enum EPodobooState : byte
    {
        Hiding,
        Accelerating,
        Deccelerating
    }
    // Start is called before the first frame update
    public EMarioGravityPull GravityPull;
    public int maximumHeight;
    public bool gravityCanFlip;
    private Vector2 position;
    private Vector2 startingPosition;
    private Vector2 velocity;
    private float hidingTime;
    private float elapsedTime;
    private float animationTimer;
    private EPodobooState state;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        position = transform.position;
        startingPosition = transform.position;
        hidingTime = Random.Range(0.0f, 10.0f);
        elapsedTime = 0.0f;
        velocity = Vector2.zero;
        animationTimer = EnemyConstants.PodobooAnimationDuration;
    }

    // Update is called once per frame
    void Update()
    {
        if (state == EPodobooState.Hiding)
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= hidingTime)
            {
                hidingTime = Random.Range(0.0f, 10.0f);
                elapsedTime = 0.0f;
                state = EPodobooState.Accelerating;
                goingUp();
            }
        }
        else if (state == EPodobooState.Accelerating)
        {
            animationTimer -= Time.deltaTime * Game.Instance.LocalTimeScale;
            if (GravityPull == EMarioGravityPull.Down)
            {
                float pct = 1.0f - (animationTimer / EnemyConstants.PodobooAnimationDuration);
                float locationY = Mathf.Lerp(transform.position.y, startingPosition.y + maximumHeight, pct);
                transform.position = new Vector2(transform.position.x, locationY);
            }

            else if (GravityPull == EMarioGravityPull.Up)
            {
                float pct = 1.0f - (animationTimer / EnemyConstants.PodobooAnimationDuration);
                float locationY = Mathf.Lerp(transform.position.y, startingPosition.y - maximumHeight, pct);
                transform.position = new Vector2(transform.position.x, locationY);
            }
            if (animationTimer <= 0.0f)
            {
                animationTimer = 0.0f;
                reachedApex();
            }
        }
        else if (state == EPodobooState.Deccelerating)
        {
            animationTimer -= Time.deltaTime * Game.Instance.LocalTimeScale;
            if (GravityPull == EMarioGravityPull.Down)
            {
                float pct = 1.0f - (animationTimer / EnemyConstants.PodobooAnimationDuration);
                float locationY = Mathf.Lerp(transform.position.y, startingPosition.y, pct);
                transform.position = new Vector2(transform.position.x, locationY);
                spriteRenderer.flipY = true;
            }

            else if (GravityPull == EMarioGravityPull.Up)
            {
                float pct = 1.0f - (animationTimer / EnemyConstants.PodobooAnimationDuration);
                float locationY = Mathf.Lerp(transform.position.y, startingPosition.y, pct);
                transform.position = new Vector2(transform.position.x, locationY);
            }
            if (animationTimer <= 0.0f)
            {
                animationTimer = 0.0f;
                hitLava();
            }
        }
    }

    void goingUp()
    {
        animationTimer = EnemyConstants.PodobooAnimationDuration;
        if (GravityPull == EMarioGravityPull.Down)
        {
            spriteRenderer.flipY = false;
        }
        else if (GravityPull == EMarioGravityPull.Up)
        {
            spriteRenderer.flipY = true;
        }
    }

    void reachedApex()
    {
        animationTimer = EnemyConstants.PodobooAnimationDuration;

        if (state == EPodobooState.Accelerating)
        {
            state = EPodobooState.Deccelerating;
        }

        if (GravityPull == EMarioGravityPull.Down)
        {
            if (gravityCanFlip)
            {
                GravityPull = EMarioGravityPull.Up;
                startingPosition.y += maximumHeight * 2;
            }
            spriteRenderer.flipY = !spriteRenderer.flipY;
        }
        else if (GravityPull == EMarioGravityPull.Up)
        {
            if (gravityCanFlip)
            {
                GravityPull = EMarioGravityPull.Up;
                startingPosition.y -= maximumHeight * 2;
            }
            else
            {
                spriteRenderer.flipY = !spriteRenderer.flipY;
            }
        }
    }

    void hitLava()
    {
        position.y = startingPosition.y;
        state = EPodobooState.Hiding;
    }
}