using UnityEngine;

public class HoldNoteController : MonoBehaviour
{
    public float fallSpeed = 5f;
    [HideInInspector] public float holdTime = 0f;

    public Transform tailTransform;
    public SpriteRenderer headSprite;

    [Header("Kéo cái Nắp (Đít) vào đây")]
    public Transform endPieceTransform;

    [Header("Tùy chỉnh độ lún (Chống hở)")]
    public float tailOverlap = 0.3f; // Đuôi lún vào mũi tên
    public float endPieceOverlap = 0.15f; // Đít lún vào đuôi (Tăng số này nếu vẫn thấy hở)

    private float spriteNativeHeight = 1f;
    private bool isBeingHeld = false;
    private float strumLineY = 0f;
    private float initialLength;
    private float tailOffset;

    void Start()
    {
        if (tailTransform != null && holdTime > 0)
        {
            SpriteRenderer tailSr = tailTransform.GetComponent<SpriteRenderer>();
            if (tailSr != null && tailSr.sprite != null)
                spriteNativeHeight = tailSr.sprite.bounds.size.y;

            float headHeight = headSprite != null ? headSprite.bounds.size.y : 1f;
            tailOffset = (headHeight / 2f) - tailOverlap;

            initialLength = fallSpeed * holdTime;

            tailTransform.localScale = new Vector3(tailTransform.localScale.x, initialLength / spriteNativeHeight, tailTransform.localScale.z);
            tailTransform.localPosition = new Vector3(0, tailOffset, 0);

            // TÍNH NĂNG MỚI: Ghim chặt nắp vào đỉnh đuôi và trừ hao độ lún
            if (endPieceTransform != null)
            {
                float endY = tailOffset + initialLength - endPieceOverlap;
                endPieceTransform.localPosition = new Vector3(0, endY, 0);
            }
        }
    }

    void Update()
    {
        // Cả cục Note trôi xuống (Đuôi và Đít tự động đi theo nhau không bao giờ bị lệch)
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (tailTransform != null && holdTime > 0)
        {
            float topEdgeY = transform.position.y + tailOffset + initialLength;
            float bottomEdgeY = transform.position.y + tailOffset;

            if (isBeingHeld) bottomEdgeY = strumLineY;

            float currentLength = topEdgeY - bottomEdgeY;

            if (isBeingHeld && currentLength <= 0)
            {
                Destroy(gameObject);
                return;
            }

            if (currentLength > 0)
            {
                tailTransform.localScale = new Vector3(tailTransform.localScale.x, currentLength / spriteNativeHeight, tailTransform.localScale.z);
                tailTransform.position = new Vector3(tailTransform.position.x, bottomEdgeY, tailTransform.position.z);
            }
        }

        if (transform.position.y + tailOffset + initialLength < -15f)
            Destroy(gameObject);
    }

    public void HitHead(float strumY)
    {
        if (headSprite != null) headSprite.enabled = false;
        strumLineY = strumY;
        isBeingHeld = true;
    }

    public void ReleaseEarly()
    {
        isBeingHeld = false;
        SpriteRenderer tailSr = tailTransform.GetComponent<SpriteRenderer>();
        if (tailSr != null) tailSr.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        if (endPieceTransform != null)
        {
            SpriteRenderer endSr = endPieceTransform.GetComponent<SpriteRenderer>();
            if (endSr != null) endSr.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        }
    }
}