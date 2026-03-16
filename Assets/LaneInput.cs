using UnityEngine;

public class LaneInput : MonoBehaviour
{
    public KeyCode inputKey;
    private GameObject currentNote = null;
    private bool isHolding = false;

    void Update()
    {
        if (currentNote == null) isHolding = false;

        // KHI VỪA BẤM XUỐNG
        if (Input.GetKeyDown(inputKey))
        {
            if (currentNote != null)
            {
                SingleNoteController singleNote = currentNote.GetComponent<SingleNoteController>();
                HoldNoteController holdNote = currentNote.GetComponent<HoldNoteController>();

                if (singleNote != null)
                {
                    singleNote.HitNote();
                    currentNote = null;
                }
                else if (holdNote != null)
                {
                    isHolding = true;
                    // Báo cho Note biết tọa độ Y của thanh hứng để nó ghim đuôi vào!
                    holdNote.HitHead(transform.position.y);
                }
            }
        }

        // KHI NHẢ PHÍM
        if (Input.GetKeyUp(inputKey))
        {
            if (isHolding && currentNote != null)
            {
                currentNote.GetComponent<HoldNoteController>().ReleaseEarly();
            }
            isHolding = false;
            currentNote = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Note") && currentNote == null)
            currentNote = collision.gameObject;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Note") && collision.gameObject == currentNote)
        {
            if (isHolding) return;
            currentNote = null;
            isHolding = false;
        }
    }
}