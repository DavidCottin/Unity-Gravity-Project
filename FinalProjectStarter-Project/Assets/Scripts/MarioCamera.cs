using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MarioCamera : MonoBehaviour
{
    public BoxCollider2D levelBoundsCollider;
    Vector2 previousLocation;
    private Vector2 CameraHeight = new Vector2(0.0f, 3.5f);

    public Vector2 ViewSize
    {
        get
        {
            float viewHeight = Camera.main.orthographicSize;
            float viewWidth = viewHeight * Camera.main.aspect;
            return new Vector2(viewWidth, viewHeight);
        }
    }

    public Vector2 getCameraHeight() { return CameraHeight; }
    public void setCameraHeight(Vector2 h) { 
        CameraHeight = h; 
    }

    // Start is called before the first frame update
    void Start()
    {
   
    }

    // Update is called once per frame
    void Update()
    {
        if (Game.Instance.GetMarioState.State != EMarioState.Dead)
        {
            // Get mario and the camera locations
            Vector2 marioLocation = Game.Instance.MarioGameObject.transform.position;
           EMarioGravityPull gravityPull = Game.Instance.MarioGameObject.GetComponent<Mario>().getGravityPull();
            Vector2 cameraLocation = transform.position;

            // Set the X value
            cameraLocation.x = Mathf.MoveTowards(cameraLocation.x, marioLocation.x, Time.deltaTime * GameConstants.MaxCameraDelta);
            if (marioLocation.y >= CameraHeight.y + GameConstants.CameraHeightOffset && gravityPull == EMarioGravityPull.Down
            || (marioLocation.y <= CameraHeight.y - GameConstants.CameraHeightOffset && gravityPull == EMarioGravityPull.Up))
            {
                // show the relevant area of the screen above Mario
                if (gravityPull == EMarioGravityPull.Down)
                {
                    cameraLocation.y = Mathf.MoveTowards(cameraLocation.y, marioLocation.y - GameConstants.CameraHeightOffset, Time.deltaTime * GameConstants.MaxCameraDelta);
                }
                else if (gravityPull == EMarioGravityPull.Up)
                {
                    cameraLocation.y = Mathf.MoveTowards(cameraLocation.y, marioLocation.y - GameConstants.CameraHeightOffset, Time.deltaTime * GameConstants.MaxCameraDelta);
                }
                
            }
            else if (marioLocation.y <= CameraHeight.y - GameConstants.CameraHeightOffset && gravityPull == EMarioGravityPull.Down
                ||  (marioLocation.y >= CameraHeight.y + GameConstants.CameraHeightOffset && gravityPull == EMarioGravityPull.Up))
                // show the relevant area of the screen below Mario
            {
                if (gravityPull == EMarioGravityPull.Down)
                {
                    cameraLocation.y = Mathf.MoveTowards(cameraLocation.y, marioLocation.y + GameConstants.CameraHeightOffset, Time.deltaTime * GameConstants.MaxCameraDelta);
                }
                else if (gravityPull == EMarioGravityPull.Up)
                {
                     cameraLocation.y = Mathf.MoveTowards(cameraLocation.y, marioLocation.y - GameConstants.CameraHeightOffset * 2, Time.deltaTime * GameConstants.MaxCameraDelta);
                }
            }
            else
            {
                if (gravityPull == EMarioGravityPull.Down)
                {
                    cameraLocation.y = Mathf.MoveTowards(cameraLocation.y, CameraHeight.y, Time.deltaTime * GameConstants.MaxCameraDelta);
                }
                else if (gravityPull == EMarioGravityPull.Up)
                {
                    cameraLocation.y = Mathf.MoveTowards(cameraLocation.y, CameraHeight.y - GameConstants.CameraHeightOffset, Time.deltaTime * GameConstants.MaxCameraDelta);
                }
            }

            // Set the camera location
            SetCameraLocation(cameraLocation);
        }
    }

    public void SetCameraLocation(Vector2 location)
    {
        Vector2 viewSize = ViewSize;
        Bounds levelBounds = levelBoundsCollider.bounds;

        float maxCameraX = levelBounds.max.x - viewSize.x;
        float minCameraX = levelBounds.min.x + viewSize.x;
        float maxCameraY = levelBounds.max.y - viewSize.y;
        float minCameraY = levelBounds.min.y + viewSize.y;

        Vector3 cameraLocation = Vector3.zero;
        cameraLocation.x = Mathf.Clamp(location.x, minCameraX, maxCameraX);
        cameraLocation.y = Mathf.Clamp(location.y, minCameraY, maxCameraY);
        cameraLocation.z = transform.position.z;

        transform.position = cameraLocation;
    }
}
