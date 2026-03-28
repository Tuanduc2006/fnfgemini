using System.Collections.Generic;
using UnityEngine;

public class EnemyNoteSpawner : MonoBehaviour
{
    [Header("Kéo Prefabs")]
    public GameObject[] singleNotePrefabs;
    public GameObject[] holdNotePrefabs;

    [Header("Strum Lines Của Địch")]
    public Transform[] strumLines;

    [Header("Tốc độ rơi cơ bản")]
    public float spawnY = 6f;
    public float fallSpeed = 5f;

    [Header("Kịch Bản Note Của Địch")]
    // Tái sử dụng lại NoteData đã nâng cấp từ bên NoteSpawner của BF
    public List<NoteData> noteSequence;

    private int noteIndex = 0;

    void Update()
    {
        // Đồng bộ thời gian với dàn loa chính của BF
        if (NoteSpawner.instance == null || NoteSpawner.instance.musicSource == null) return;
        AudioSource musicSource = NoteSpawner.instance.musicSource;

        while (noteIndex < noteSequence.Count)
        {
            NoteData currentNote = noteSequence[noteIndex];

            // TÍNH TOÁN TỐC ĐỘ RIÊNG CHO TỪNG NOTE CỦA ĐỊCH
            float currentSpeed = fallSpeed * currentNote.speedMultiplier;

            float timeToReachTarget = Mathf.Abs(spawnY - strumLines[currentNote.lane].position.y) / currentSpeed;
            float spawnTime = currentNote.hitTime - timeToReachTarget;

            if (musicSource.time >= spawnTime)
            {
                SpawnNote(currentNote, currentSpeed);
                noteIndex++;
            }
            else
            {
                break;
            }
        }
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
                // ÉP TỐC ĐỘ MỚI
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
                    // ÉP TỐC ĐỘ MỚI
                    controller.fallSpeed = speed;
                    controller.holdTime = note.holdTime;
                }
            }
        }
    }
}