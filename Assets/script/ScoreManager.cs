using System.Collections.Generic; // Cần thêm dòng này để xài List
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [Header("Vị trí nổ chữ và số")]
    public GameObject hitEffectPrefab;
    public Transform judgementSpawnPos;
    public Transform comboSpawnPos;

    [Header("Ảnh Chữ Đánh Giá")]
    public Sprite sickSprite;
    public Sprite goodSprite;
    public Sprite badSprite;
    public Sprite shitSprite;

    [Header("Ảnh COMBO và Số")]
    public Sprite comboTextSprite;
    public Sprite[] numberSprites;
    public float numberSpacing = 0.6f;

    private int currentCombo = 0;
    private bool isQuitting = false;

    // BỘ NHỚ CỦA TRỌNG TÀI: Dùng để nhớ mặt mấy cái chữ cũ đặng còn xóa!
    private GameObject currentJudgementObj;
    private GameObject currentComboTextObj;
    private List<GameObject> currentNumberObjs = new List<GameObject>();

    void Awake() { instance = this; }
    void OnApplicationQuit() { isQuitting = true; }

    public void EvaluateHit(float distance)
    {
        Sprite hitSprite = null;

        if (distance <= 0.3f) hitSprite = sickSprite;
        else if (distance <= 0.6f) hitSprite = goodSprite;
        else hitSprite = badSprite;

        currentCombo++;

        SpawnJudgement(hitSprite);
        SpawnCombo();
    }

    public void Miss()
    {
        currentCombo = 0;
        SpawnJudgement(shitSprite);
    }

    // HÀM NỔ CHỮ ĐÁNH GIÁ ĐÃ ĐƯỢC NÂNG CẤP
    private void SpawnJudgement(Sprite spriteToDisplay)
    {
        if (isQuitting || hitEffectPrefab == null || spriteToDisplay == null) return;

        // XÓA NGAY CHỮ CŨ (Nếu có)
        if (currentJudgementObj != null) Destroy(currentJudgementObj);

        // NỔ CHỮ MỚI
        currentJudgementObj = Instantiate(hitEffectPrefab, judgementSpawnPos.position, Quaternion.identity);
        currentJudgementObj.GetComponent<SpriteRenderer>().sprite = spriteToDisplay;
    }

    // HÀM NỔ COMBO ĐÃ ĐƯỢC NÂNG CẤP
    private void SpawnCombo()
    {
        if (isQuitting || numberSprites == null || numberSprites.Length < 10) return;

        // 1. XÓA VÀ NỔ LẠI CHỮ "COMBO"
        if (currentComboTextObj != null) Destroy(currentComboTextObj);

        if (comboTextSprite != null)
        {
            Vector3 textPos = new Vector3(comboSpawnPos.position.x - 1.5f, comboSpawnPos.position.y, 0);
            currentComboTextObj = Instantiate(hitEffectPrefab, textPos, Quaternion.identity);
            currentComboTextObj.GetComponent<SpriteRenderer>().sprite = comboTextSprite;
        }

        // 2. XÓA HẾT MẤY CON SỐ CŨ (001)
        foreach (GameObject numObj in currentNumberObjs)
        {
            if (numObj != null) Destroy(numObj);
        }
        currentNumberObjs.Clear(); // Xóa sạch bộ nhớ

        // 3. NỔ DÃY SỐ MỚI (002)
        string comboString = currentCombo.ToString("D3");
        float startX = comboSpawnPos.position.x - 0.2f;

        for (int i = 0; i < comboString.Length; i++)
        {
            int digit = comboString[i] - '0';
            Vector3 spawnPos = new Vector3(startX + (i * numberSpacing), comboSpawnPos.position.y, 0);

            GameObject newNum = Instantiate(hitEffectPrefab, spawnPos, Quaternion.identity);
            newNum.GetComponent<SpriteRenderer>().sprite = numberSprites[digit];

            // Lưu con số mới vào bộ nhớ để lát sau còn xóa
            currentNumberObjs.Add(newNum);
        }
    }
}