using UnityEngine;

public class BoyfriendController : MonoBehaviour
{
    public static BoyfriendController instance;
    public Animator anim;
    public bool isReadyToIdle = true;

    private float resetTimer = 0f;
    public float holdTime = 0.4f;
    private bool isMissing = false;

    // ==== MỚI: THANH TRƯỢT ÂM LƯỢNG ====
    [Header("Âm thanh Miss (Bruh)")]
    public AudioClip missSound;

    [Range(0f, 1f)] // Tạo thanh trượt từ 0 (Im lặng) đến 1 (To nhất)
    [Tooltip("Kéo để chỉnh âm lượng tiếng Miss nhỏ lại")]
    public float missVolume = 0.5f; // Mặc định để mức 50%

    private AudioSource sfxSource;

    void Awake()
    {
        instance = this;
        anim = GetComponent<Animator>();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    void Update()
    {
        if (resetTimer > 0)
        {
            resetTimer -= Time.deltaTime;
            if (resetTimer <= 0 && !isReadyToIdle)
            {
                isReadyToIdle = true;
                isMissing = false;

                float syncPhase = 0f;
                if (EnemyController.instance != null && EnemyController.instance.isReadyToIdle)
                {
                    AnimatorStateInfo enemyInfo = EnemyController.instance.anim.GetCurrentAnimatorStateInfo(0);
                    if (enemyInfo.IsName("IdleAnimation"))
                    {
                        syncPhase = enemyInfo.normalizedTime % 1.0f;
                    }
                }
                anim.Play("Idle", 0, syncPhase);
            }
        }
    }

    public void PlaySing(int lane)
    {
        isReadyToIdle = false;
        isMissing = false;
        resetTimer = holdTime;

        if (NoteSpawner.instance != null) NoteSpawner.instance.UnmuteVocals();

        string animName = lane == 0 ? "SingLeft" : lane == 1 ? "SingDown" : lane == 2 ? "SingUp" : "SingRight";
        AnimatorStateInfo currentInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (!currentInfo.IsName(animName)) anim.Play(animName, -1, 0f);
    }

    public void HoldSingAnimation(int lane)
    {
        if (isMissing) return;

        isReadyToIdle = false;
        resetTimer = holdTime;

        if (NoteSpawner.instance != null) NoteSpawner.instance.UnmuteVocals();

        string animName = lane == 0 ? "SingLeft" : lane == 1 ? "SingDown" : lane == 2 ? "SingUp" : "SingRight";
        AnimatorStateInfo currentInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (!currentInfo.IsName(animName)) anim.Play(animName, -1, 0f);
    }

    public void PlayMiss(int lane)
    {
        isReadyToIdle = false;
        isMissing = true;
        resetTimer = holdTime;

        if (NoteSpawner.instance != null) NoteSpawner.instance.MuteVocals(0.5f);

        if (missSound != null && sfxSource != null)
        {
            // Cập nhật âm lượng theo thanh trượt bạn vừa kéo
            sfxSource.volume = missVolume;
            sfxSource.PlayOneShot(missSound);
        }

        string animName = lane == 0 ? "LeftMiss" : lane == 1 ? "DownMiss" : lane == 2 ? "UpMiss" : "RightMiss";
        AnimatorStateInfo currentInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (!currentInfo.IsName(animName)) anim.Play(animName, -1, 0f);
    }
}