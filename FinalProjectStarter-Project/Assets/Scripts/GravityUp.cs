using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GravityUp : MonoBehaviour
{
    // Start is called before the first frame update
    protected bool touchingMario;
    protected Mario mario;
    void Start()
    {
        touchingMario = false;
        mario = FindObjectOfType<Mario>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mario.getGravityPull() != EMarioGravityPull.Up && touchingMario)
        {
            mario.setGravityPull(EMarioGravityPull.Up);
            BreakableBlock.gravityPull = EMarioGravityPull.Up;
        }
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
            else if (enemyType == EEnemyType.Boss)
            {
                BoomBoom boomBoom = other.gameObject.GetComponent<BoomBoom>();
                if (boomBoom.getGravityPull() != EMarioGravityPull.Up)
                {
                    boomBoom.setGravityPull(EMarioGravityPull.Up);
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
    }

    protected void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Mario"))
        {
            touchingMario = false;
        }
    }
}
