using UnityEngine;

public class HitEffect : MonoBehaviour
{
    public float floatSpeed = 1.5f; // Tốc độ bay lên
    public float fadeSpeed = 2f;    // Tốc độ mờ đi

    private SpriteRenderer sr;
    private Color color;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) color = sr.color;
    }

    void Update()
    {
        // Bay từ từ lên trên
        transform.Translate(Vector3.up * floatSpeed * Time.deltaTime);

        // Làm mờ ảnh (Giảm Alpha)
        if (sr != null)
        {
            color.a -= fadeSpeed * Time.deltaTime;
            sr.color = color;

            // Mờ hết thì tự hủy cho nhẹ máy
            if (color.a <= 0) Destroy(gameObject);
        }
    }
}