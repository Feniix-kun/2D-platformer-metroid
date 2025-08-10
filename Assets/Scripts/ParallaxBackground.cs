using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private float startPosX, startPosY, lengthX;
    private float initialCamY;

    public GameObject cam;
    public float parallaxEffectX;

    [Range(0f, 1f)]
    public float earlyThresholdPercent = 0.2f;

    void Start()
    {
        startPosX = transform.position.x;
        startPosY = transform.position.y;
        lengthX = GetComponent<SpriteRenderer>().bounds.size.x;
        initialCamY = cam.transform.position.y;
    }

    void LateUpdate()
    {
        float camX = cam.transform.position.x;
        float camY = cam.transform.position.y;

        float distanceX = camX * parallaxEffectX;
        float movementX = camX * (1 - parallaxEffectX);

        float deltaY = camY - initialCamY;

        transform.position = new Vector3(startPosX + distanceX, startPosY + deltaY, transform.position.z);

        float thresholdX = lengthX * earlyThresholdPercent;
        if (movementX > startPosX + lengthX - thresholdX)
        {
            startPosX += lengthX;
        }
        else if (movementX < startPosX - lengthX + thresholdX)
        {
            startPosX -= lengthX;
        }


    }
}