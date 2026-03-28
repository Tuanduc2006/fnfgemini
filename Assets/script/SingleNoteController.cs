using UnityEngine;

public class SingleNoteController : MonoBehaviour
{
    public float fallSpeed = 5f;

    void Update()
    {
        // Rơi xuống
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // Hủy nếu trượt (Miss)
        if (transform.position.y < -15f) Destroy(gameObject);
    }

    // Gọi hàm này khi bấm trúng
    public void HitNote()
    {
        Destroy(gameObject); // Ăn 1 phát là xóa luôn mũi tên
    }
}