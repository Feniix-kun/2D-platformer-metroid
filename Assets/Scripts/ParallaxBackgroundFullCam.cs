using UnityEngine;

public class ParallaxBackgroundFullCam : MonoBehaviour
{
    private float startPosX, length;
    private float startPosY;

    public GameObject cam;
    public float parallaxEffectX;

    private float backgroundTopY;
    private float camHalfHeight;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        startPosX = transform.position.x;
        startPosY = transform.position.y;
        length = spriteRenderer.bounds.size.x;

        backgroundTopY = spriteRenderer.bounds.max.y; // верхняя граница фона
        camHalfHeight = Camera.main.orthographicSize; // половина высоты камеры
    }

    void FixedUpdate()
    {
        // --- Горизонтальный параллакс ---
        float distanceX = cam.transform.position.x * parallaxEffectX;
        float movementX = cam.transform.position.x * (1 - parallaxEffectX);

        float posX = startPosX + distanceX;

        // --- Вертикальное смещение ---
        float cameraTopY = cam.transform.position.y + camHalfHeight;
        float posY;

        if (cameraTopY <= backgroundTopY)
        {
            // Фон стоит на месте по Y
            posY = startPosY;
        }
        else
        {
            // Камера выше фона — фон поднимается вместе с камерой
            float deltaY = cameraTopY - backgroundTopY;
            posY = startPosY + deltaY;
        }

        transform.position = new Vector3(posX, posY, transform.position.z);

        // --- Бесконечный горизонтальный скролл ---
        if (movementX > startPosX + length)
        {
            startPosX += length;
        }
        else if (movementX < startPosX - length)
        {
            startPosX -= length;
        }
    }
}
