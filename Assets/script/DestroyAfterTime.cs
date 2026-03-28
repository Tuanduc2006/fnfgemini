using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    public float lifeTime = 0.3f; // Nổ xong 0.3s là biến mất cho nhẹ máy

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}