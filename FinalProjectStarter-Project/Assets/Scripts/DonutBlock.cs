using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Thwomp;

public class DonutBlock : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    public BoxCollider2D topCollider;
    public BoxCollider2D bottomCollider;
    public EMarioGravityPull GravityPull;
    float DonutWaitTime;
    Vector2 position;
    bool touchingMario;
    Mario mario;
    public enum DonutBlockState : byte
    {
       Inactive,
       Active,
       Falling
    }
    DonutBlockState state;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        DonutWaitTime = 0.0f;
        touchingMario = false;
        mario = FindObjectOfType<Mario>();
    }

    // Update is called once per frame
    void Update()
    {
        DonutWaitTime += Time.deltaTime;
        if (state == DonutBlockState.Active && DonutWaitTime >= GameConstants.DonutWaitTime)
        {
            SetState(DonutBlockState.Falling);
        }
        else if (state == DonutBlockState.Falling)
        {
            float deltaTime = GameConstants.DonutSpeed * Time.deltaTime * Game.Instance.LocalTimeScale;
            if (GravityPull == EMarioGravityPull.Up)
            {
                deltaTime *= -1;
            }
            if (touchingMario)
            {
                Vector2 marioPosition = mario.transform.position;
                marioPosition.y -= deltaTime;
                mario.transform.position = marioPosition;

                position = transform.position;
                position.y -= deltaTime;
                transform.position = position;
            }
            else
            {
                position = transform.position;
                position.y -= deltaTime;
                transform.position = position;
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.gameObject.CompareTag("Mario") && state == DonutBlockState.Inactive)
        {
            SetState(DonutBlockState.Active);
        }
        touchingMario = true;
    }
    private void OnTriggerExit2D(Collider2D other)
    {

        if (state != DonutBlockState.Falling)
        {
            SetState(DonutBlockState.Inactive);
        }
        touchingMario = false;
    }
    public void SetState(DonutBlockState State)
    {
        DonutWaitTime = 0.0f;
        state = State;
        if (state == DonutBlockState.Inactive)
        {
            animator.Play("DonutBlockYellow");
        }
        else
        {
            animator.Play("DonutBlockRed");
        }
    }
}
