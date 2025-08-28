using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingStars : MonoBehaviour
{
    Vector2 displacement;
    Vector2 position;
    float lifeTime;
    float flickerRate;
    bool shouldRender;
    SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        shouldRender = true;
        flickerRate = GameConstants.flickerRate;
        lifeTime = GameConstants.maxLifeTime;
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        position = transform.position;
        position += displacement;
        transform.position = position;
        lifeTime -= Time.deltaTime * Game.Instance.LocalTimeScale;
        flickerRate -= Time.deltaTime * Game.Instance.LocalTimeScale;
        if (lifeTime < 0)
        {
            Destroy(gameObject);
        }
        if (flickerRate < 0)
        {
            flickerRate = GameConstants.flickerRate;
            if (spriteRenderer.enabled)
            {
                spriteRenderer.enabled = false;
            }
            else if (!spriteRenderer.enabled)
            {
                spriteRenderer.enabled = true;
            }
        }

    }

    public void Spawn(Vector2 impulse)
    {

       displacement = impulse;
    }
}
