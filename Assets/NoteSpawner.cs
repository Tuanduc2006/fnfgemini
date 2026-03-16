using UnityEngine;

[System.Serializable]
public class NoteData
{
    public int lane;
    public float hitTime;
    public float holdTime;
}

public class NoteSpawner : MonoBehaviour
{
    [Header("Âm thanh (Nhạc & Giọng)")]
    public AudioSource musicSource; // Kéo loa chứa Inst vào đây
    public AudioSource vocalSource; // Kéo loa chứa Voices vào đây

    [Header("Kéo 4 Prefab Note Đơn (Trái, Xuống, Lên, Phải)")]
    public GameObject[] singleNotePrefabs;

    [Header("Kéo 4 Prefab Hold Note (Trái, Xuống, Lên, Phải)")]
    public GameObject[] holdNotePrefabs;

    public Transform[] strumLines;
    public float spawnY = 6f;
    public float fallSpeed = 5f;

    [Header("Kịch Bản Note Của Bạn")]
    public NoteData[] noteSequence;

    private int currentIndex = 0;

    void Start()
    {
        // Bật cả nhạc nền và giọng hát cùng 1 lúc để chúng khớp nhịp!
        if (musicSource != null) musicSource.Play();
        if (vocalSource != null) vocalSource.Play();
    }

    void Update()
    {
        if (musicSource == null) return;

        // Vẫn lấy thời gian chuẩn từ bài nhạc nền làm mốc
        float currentMusicTime = musicSource.time;

        float distance = spawnY - strumLines[0].position.y;
        float timeToFall = distance / fallSpeed;

        while (currentIndex < noteSequence.Length)
        {
            float exactSpawnTime = noteSequence[currentIndex].hitTime - timeToFall;

            if (currentMusicTime >= exactSpawnTime)
            {
                SpawnNote(noteSequence[currentIndex]);
                currentIndex++;
            }
            else
            {
                break;
            }
        }
    }

    void SpawnNote(NoteData data)
    {
        Vector3 spawnPos = new Vector3(strumLines[data.lane].position.x, spawnY, 0);

        if (data.holdTime <= 0)
        {
            GameObject newNote = Instantiate(singleNotePrefabs[data.lane], spawnPos, Quaternion.identity);
            SingleNoteController controller = newNote.GetComponent<SingleNoteController>();
            if (controller != null) controller.fallSpeed = this.fallSpeed;
        }
        else
        {
            GameObject newNote = Instantiate(holdNotePrefabs[data.lane], spawnPos, Quaternion.identity);
            HoldNoteController controller = newNote.GetComponent<HoldNoteController>();
            if (controller != null)
            {
                controller.holdTime = data.holdTime;
                controller.fallSpeed = this.fallSpeed;
            }
        }
    }
}