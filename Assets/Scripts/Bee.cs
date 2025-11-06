using UnityEngine;

public class Bee : MonoBehaviour
{
    public float speed = 2f;
    public float waveAmplitude = 0.2f; // Dalga yüksekliði
    public float waveFrequency = 2f;   // Dalga hýzý

    private bool movingRight = true;
    private Vector3 originalScale;
    private float startY;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        startY = transform.position.y;
    }

    void Update()
    {
        // Z mesafesi farký
        //float camDistance = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
        float camDistance = 5.0f;
        float leftBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, camDistance)).x;
        float rightBound = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, camDistance)).x;

        float beeLeft = spriteRenderer.bounds.min.x;
        float beeRight = spriteRenderer.bounds.max.x;

        // Yüksekliði dalgalý yap
        float waveY = startY + Mathf.Sin(Time.time * waveFrequency) * waveAmplitude;

        // Hareket yönü
        float moveDirection = movingRight ? 1f : -1f;
        transform.position += new Vector3(moveDirection * speed * Time.deltaTime, 0f, 0f);

        // Y pozisyonunu ayrý kontrol et
        transform.position = new Vector3(transform.position.x, waveY, transform.position.z);

        // Yön deðiþtirme kontrolü
        if (movingRight && beeRight > rightBound)
        {
            movingRight = false;
            FlipSprite();
        }
        else if (!movingRight && beeLeft < leftBound)
        {
            movingRight = true;
            FlipSprite();
        }
    }

    void FlipSprite()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
