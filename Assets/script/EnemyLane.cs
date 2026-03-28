using System.Collections.Generic;
using UnityEngine;

public class EnemyLane : MonoBehaviour
{
    public int laneIndex;
    private List<GameObject> notesInTrigger = new List<GameObject>();
    private HoldNoteController activeHoldNote = null;

    void Update()
    {
        notesInTrigger.RemoveAll(note => note == null);

        // ĐỊCH TỰ ĐỘNG BẮT NOTE KHI RƠI VÀO TÂM
        if (notesInTrigger.Count > 0)
        {
            GameObject closestNote = notesInTrigger[0];

            // Nếu Note vừa rơi qua tâm (Khoảng cách cực nhỏ) -> Địch tự cắn Note!
            if (closestNote != null && closestNote.transform.position.y <= transform.position.y + 0.1f)
            {
                SingleNoteController singleNote = closestNote.GetComponent<SingleNoteController>();
                HoldNoteController holdNote = closestNote.GetComponent<HoldNoteController>();

                if (singleNote != null)
                {
                    notesInTrigger.Remove(closestNote);
                    singleNote.HitNote();
                    if (EnemyController.instance != null) EnemyController.instance.PlaySing(laneIndex);
                }
                else if (holdNote != null)
                {
                    notesInTrigger.Remove(closestNote);
                    activeHoldNote = holdNote;
                    holdNote.HitHead(transform.position.y);
                    if (EnemyController.instance != null) EnemyController.instance.PlaySing(laneIndex);
                }
            }
        }

        // ==== CHÌA KHÓA CỦA ĐỊCH: DUY TRÌ HOLD NOTE ====
        // Nếu cái đuôi Note vẫn đang trôi qua, Địch sẽ liên tục gia hạn hơi hát!
        if (activeHoldNote != null)
        {
            if (EnemyController.instance != null) EnemyController.instance.HoldSingAnimation(laneIndex);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Note") && !notesInTrigger.Contains(collision.gameObject))
        {
            notesInTrigger.Add(collision.gameObject);
        }
    }
}