using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DonutBlock;

public class QuestionMarkBall : Pickup
{
    // Start is called before the first frame update
    void Start()
    {
        pickupType = EPickupType.Victory;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Mario"))
        {
            Game.Instance.GameWon();
        }
    }
}
