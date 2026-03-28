using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController instance;
    public Camera mainCam;

    [Header("Cài đặt Nhịp Đập Mặc Định (Default Bop)")]
    [Tooltip("Kích thước Camera gốc (thường là 5)")]
    public float baseZoom = 5f;

    [Tooltip("Độ giật mặc định nếu không được chỉ định (Dùng cho Auto-Bop)")]
    public float defaultBopIntensity = 0.15f;

    [Tooltip("Tốc độ nảy về bình thường (Số càng lớn nảy càng nhanh)")]
    public float bopSpeed = 5f;

    void Awake()
    {
        instance = this;
        if (mainCam == null) mainCam = Camera.main;

        if (mainCam != null) baseZoom = mainCam.orthographicSize;
    }

    void Update()
    {
        if (mainCam != null)
        {
            // Hiệu ứng lò xo: Thu camera về lại kích thước gốc
            mainCam.orthographicSize = Mathf.Lerp(mainCam.orthographicSize, baseZoom, Time.deltaTime * bopSpeed);
        }
    }

    // ==== MỚI: HÀM BUMP CÓ THỂ CHỈNH ĐỘ MẠNH YẾU ====
    // Nếu gọi Bump() không có số, nó dùng defaultBopIntensity
    public void Bump(float intensity = -1f)
    {
        if (mainCam == null) return;

        float actualIntensity = intensity;

        // Nếu không được truyền số (hoặc số âm), hãy dùng số mặc định ở Inspector
        if (actualIntensity <= 0f)
        {
            actualIntensity = defaultBopIntensity;
        }

        // ÉP CÀMERA GIẬT THEO CƯỜNG ĐỘ MỚI
        mainCam.orthographicSize = baseZoom - actualIntensity;
    }
}