using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class NoteData
{
    public int lane;
    public float hitTime;
    public float holdTime;
    public float speedMultiplier = 1f;
}

// ==== ĐỊNH NGHĨA DỮ LIỆU ĐẬP CAMERA (Có Giây và Độ Mạnh) ====
[System.Serializable]
public class CameraBopData
{
    [Tooltip("Chính xác giây muốn màn hình đập (VD: 1.5)")]
    public float time;

    [Tooltip("Độ mạnh (Số càng lớn giật càng mạnh, VD: 0.2 là mạnh, 0.05 là nhẹ)")]
    public float intensity = 0.15f; // Mặc định để mức trung bình
}

public class NoteSpawner : MonoBehaviour
{
    public static NoteSpawner instance;

    [Header("Âm thanh (Nhạc & Giọng)")]
    public AudioSource musicSource;
    public AudioSource vocalSource;

    [Header("Kéo Prefabs")]
    public GameObject[] singleNotePrefabs;
    public GameObject[] holdNotePrefabs;

    [Header("Strum Lines")]
    public Transform[] strumLines;

    [Header("Tốc độ rơi cơ bản")]
    public float spawnY = 6f;
    public float fallSpeed = 5f;

    [Header("Kịch Bản Note")]
    public List<NoteData> noteSequence;

    [Header("Cài đặt Nhịp điệu")]
    public int bpm = 120;

    // ==== NÂNG CẤP: TỰ DO CHỈNH THỜI GIAN VÀ ĐỘ MẠNH ====
    [Header("Nhịp Đập Camera (Camera Bop)")]
    [Tooltip("Tích vào đây nếu bạn muốn TỰ ĐIỀN thời gian và độ mạnh bằng tay")]
    public bool useCustomBopSettings = true;

    [Tooltip("Điền thời gian và độ mạnh cho từng nhịp đập")]
    public List<CameraBopData> customBops;

    [Tooltip("Chỉ dùng khi BỎ TÍCH ô ở trên (Auto-Bop, dùng default intensity của CameraController)")]
    public int cameraBopInterval = 4;

    private int noteIndex = 0;
    private double beatInterval;
    private int lastBeat = -1;
    private float vocalMuteTimer = 0f;

    private int currentBopIndex = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (musicSource != null) musicSource.Play();
        if (vocalSource != null) vocalSource.Play();

        beatInterval = 60.0 / bpm;
        lastBeat = -1;
        currentBopIndex = 0; // Reset lại danh sách đập
    }

    void Update()
    {
        if (musicSource == null) return;

        // Xử lý phạt tắt Mic
        if (vocalMuteTimer > 0)
        {
            vocalMuteTimer -= Time.deltaTime;
            if (vocalMuteTimer <= 0 && vocalSource != null) vocalSource.volume = 1f;
        }

        // --- MÁY ĐẾM NHỊP CAMERA ---
        if (useCustomBopSettings)
        {
            // CÁCH CHĂM: Đập chính xác giây VÀ độ mạnh bạn đã ghi
            while (currentBopIndex < customBops.Count && musicSource.time >= customBops[currentBopIndex].time)
            {
                if (CameraController.instance != null)
                {
                    // LẤY ĐÚNG ĐỘ MẠNH CỦA NHỊP ĐẬP NÀY ĐỂ TRUYỀN VÀO CAMERA
                    CameraController.instance.Bump(customBops[currentBopIndex].intensity);
                }
                currentBopIndex++;
            }
        }
        else
        {
            // CÁCH LƯỜI: Auto-Bop (dùng Default Intensity trong CameraController)
            int currentBeat = Mathf.FloorToInt((float)(musicSource.time / beatInterval));
            if (currentBeat > lastBeat)
            {
                lastBeat = currentBeat;
                if (cameraBopInterval > 0 && currentBeat % cameraBopInterval == 0)
                {
                    if (CameraController.instance != null)
                    {
                        // Gọi hàm rỗng để dùng Default Intensity
                        CameraController.instance.Bump();
                    }
                }
            }
        }

        // --- XỬ LÝ RƠI NOTE ---
        while (noteIndex < noteSequence.Count)
        {
            NoteData currentNote = noteSequence[noteIndex];
            float currentSpeed = fallSpeed * currentNote.speedMultiplier;
            float timeToReachTarget = Mathf.Abs(spawnY - strumLines[currentNote.lane].position.y) / currentSpeed;
            float spawnTime = currentNote.hitTime - timeToReachTarget;

            if (musicSource.time >= spawnTime)
            {
                SpawnNote(currentNote, currentSpeed);
                noteIndex++;
            }
            else break;
        }
    }

    public void MuteVocals(float duration)
    {
        if (vocalSource != null) vocalSource.volume = 0f;
        vocalMuteTimer = duration;
    }

    public void UnmuteVocals()
    {
        if (vocalSource != null) vocalSource.volume = 1f;
        vocalMuteTimer = 0f;
    }

    void SpawnNote(NoteData note, float speed)
    {
        if (note.lane < 0 || note.lane >= 4) return;
        Vector3 spawnPos = new Vector3(strumLines[note.lane].position.x, spawnY, 0);

        if (note.holdTime <= 0)
        {
            if (singleNotePrefabs.Length > note.lane && singleNotePrefabs[note.lane] != null)
            {
                GameObject newNote = Instantiate(singleNotePrefabs[note.lane], spawnPos, Quaternion.identity);
                SingleNoteController controller = newNote.GetComponent<SingleNoteController>();
                if (controller != null) controller.fallSpeed = speed;
            }
        }
        else
        {
            if (holdNotePrefabs.Length > note.lane && holdNotePrefabs[note.lane] != null)
            {
                GameObject newNote = Instantiate(holdNotePrefabs[note.lane], spawnPos, Quaternion.identity);
                HoldNoteController controller = newNote.GetComponent<HoldNoteController>();
                if (controller != null)
                {
                    controller.fallSpeed = speed;
                    controller.holdTime = note.holdTime;
                }
            }
        }
    }
}