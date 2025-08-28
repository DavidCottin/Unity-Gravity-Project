using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EPickupType : byte
{
    Unknown,
    Mushroom,
    Coin,
    Victory,
    _1UpMushroom //identifiers cannot start with an integer.
}

public enum EPickupState : byte
{
    Unknown,
    Spawning,
    Active
}

public class Pickup : MonoBehaviour
{
    protected EPickupType pickupType = EPickupType.Unknown;
    protected EPickupState pickupState = EPickupState.Unknown;
    protected EMarioGravityPull pickupGravityPull;
    private Vector2 start;
    private Vector2 target;
    private float spawnTime;

    protected float eulerAngZ = 0.0f;
    protected float currentY;
    protected float shiftAnimationTime = 0.0f;
    protected float flipAnimationTime = 0.0f;
    protected float Pi;
    protected Vector2 flipPosition = Vector2.zero;
    public EPickupType PickupType { get { return pickupType; } }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (pickupState == EPickupState.Spawning)
        {

            if (spawnTime > 0.0f)
            {
                spawnTime -= Time.deltaTime;

                float pct = 1.0f - (spawnTime / PickupConstants.PickupAnimationDuration);
                float x = Mathf.Lerp(start.x, target.x, pct);
                float y = Mathf.Lerp(start.y, target.y, pct);

                transform.position = new Vector3(x, y, 1.0f);

                if (spawnTime <= 0.0f)
                {
                    spawnTime = 0.0f;

                    transform.position = new Vector3(target.x, target.y, 1.0f);
                    pickupState = EPickupState.Active;
                    OnPickupActive();
                }
            }
        }
    }

    public void Spawn(EMarioGravityPull GravityPull)
    {
        pickupState = EPickupState.Spawning;
        spawnTime = PickupConstants.PickupAnimationDuration;

        start = transform.position;
        if (GravityPull == EMarioGravityPull.Down)
            target = start + new Vector2(0.0f, 1.0f);
        else if (GravityPull == EMarioGravityPull.Up)
            target = start + new Vector2(0.0f, 0.0f);
        setGravityPull(GravityPull);
    }

    protected virtual void OnPickupActive()
    {
        // Override this method in derived classes, if needed
    }

    public void setGravityPull(EMarioGravityPull g)
    {
        if ((flipAnimationTime > 0.0f || shiftAnimationTime > 0.0f))
        {
            return;
        }

        if (g == EMarioGravityPull.Down)
        {
            GetComponent<Rigidbody2D>().gravityScale = 1;
        }
        else if (g == EMarioGravityPull.Up)
        {

            GetComponent<Rigidbody2D>().gravityScale = -1;
            Pi = 180.0f;
        }
        pickupGravityPull = g;
        flipPosition = transform.position;

        shiftAnimationTime = MarioConstants.GravityShiftAnimationDuration;
        flipAnimationTime = MarioConstants.GravityFlipAnimationDuration;

    }
    public EMarioGravityPull getGravityPull()
    {
        return pickupGravityPull;
    }
}

