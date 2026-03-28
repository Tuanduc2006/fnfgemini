using System.Collections.Generic;
using UnityEngine;

public class LaneInput : MonoBehaviour
{
    public KeyCode inputKey;
    public int laneIndex;

    public Sprite defaultSprite;
    public Sprite pressedSprite;
    public Sprite confirmSprite;
    public GameObject noteSplashPrefab;

    private SpriteRenderer sr;
    private List<GameObject> notesInTrigger = new List<GameObject>();
    private HoldNoteController activeHoldNote = null;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (defaultSprite != null) sr.sprite = defaultSprite;
    }

    void Update()
    {
        notesInTrigger.RemoveAll(note => note == null);

        if (Input.GetKeyDown(inputKey))
        {
            if (notesInTrigger.Count > 0)
            {
                GameObject closestNote = null;
                float minDistance = 999f;

                foreach (GameObject note in notesInTrigger)
                {
                    if (note == null) continue;
                    float dist = Mathf.Abs(note.transform.position.y - transform.position.y);
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        closestNote = note;
                    }
                }

                if (closestNote != null)
                {
                    SingleNoteController singleNote = closestNote.GetComponent<SingleNoteController>();
                    HoldNoteController holdNote = closestNote.GetComponent<HoldNoteController>();

                    bool isHit = false;

                    if (singleNote != null)
                    {
                        notesInTrigger.Remove(closestNote);
                        singleNote.HitNote();
                        isHit = true;
                    }
                    else if (holdNote != null)
                    {
                        notesInTrigger.Remove(closestNote);
                        activeHoldNote = holdNote;
                        holdNote.HitHead(transform.position.y);
                        isHit = true;
                    }

                    if (isHit)
                    {
                        ScoreManager.instance.EvaluateHit(minDistance);
                        if (BoyfriendController.instance != null) BoyfriendController.instance.PlaySing(laneIndex);

                        if (confirmSprite != null) sr.sprite = confirmSprite;
                        if (minDistance <= 0.3f && noteSplashPrefab != null)
                        {
                            Instantiate(noteSplashPrefab, transform.position, Quaternion.identity);
                        }
                    }
                }
            }
            else
            {
                if (pressedSprite != null) sr.sprite = pressedSprite;
            }
        }

        // KHI ĐANG GIỮ PHÍM (Hold Note)
        if (Input.GetKey(inputKey) && activeHoldNote != null)
        {
            // Báo cho BF biết đang giữ phím số mấy để lỡ khóc thì hát lại dáng đó
            if (BoyfriendController.instance != null) BoyfriendController.instance.HoldSingAnimation(laneIndex);
            if (confirmSprite != null) sr.sprite = confirmSprite;
        }

        if (Input.GetKeyUp(inputKey))
        {
            if (defaultSprite != null) sr.sprite = defaultSprite;

            if (activeHoldNote != null)
            {
                activeHoldNote.ReleaseEarly();
                ScoreManager.instance.Miss();
                if (BoyfriendController.instance != null) BoyfriendController.instance.PlayMiss(laneIndex);
                activeHoldNote = null;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Note") && !notesInTrigger.Contains(collision.gameObject))
            notesInTrigger.Add(collision.gameObject);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Note"))
        {
            GameObject exitingNote = collision.gameObject;
            if (notesInTrigger.Contains(exitingNote))
            {
                notesInTrigger.Remove(exitingNote);
                ScoreManager.instance.Miss();
                if (BoyfriendController.instance != null) BoyfriendController.instance.PlayMiss(laneIndex);
                Destroy(exitingNote);
            }
        }
    }
}