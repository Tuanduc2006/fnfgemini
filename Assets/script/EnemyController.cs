using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public static EnemyController instance;
    public Animator anim;
    public bool isReadyToIdle = true;

    private float resetTimer = 0f;
    public float holdTime = 0.4f;

    [Header("Micro-Shifting Offsets")]
    public float idleOffsetX = 0f;
    public float idleOffsetY = 0f;
    public float singLeftOffsetX = 0f;
    public float singLeftOffsetY = 0f;
    public float singDownOffsetX = 0f;
    public float singDownOffsetY = 0f;
    public float singUpOffsetX = 0f;
    public float singUpOffsetY = 0f;
    public float singRightOffsetX = 0f;
    public float singRightOffsetY = 0f;

    private Vector3 originalPosition;

    void Awake()
    {
        instance = this;
        anim = GetComponent<Animator>();
        originalPosition = transform.position;
    }

    void Update()
    {
        if (resetTimer > 0)
        {
            resetTimer -= Time.deltaTime;
            if (resetTimer <= 0 && !isReadyToIdle)
            {
                isReadyToIdle = true;
                float syncPhase = 0f;
                if (BoyfriendController.instance != null && BoyfriendController.instance.isReadyToIdle)
                {
                    AnimatorStateInfo bfInfo = BoyfriendController.instance.anim.GetCurrentAnimatorStateInfo(0);
                    if (bfInfo.IsName("Idle"))
                    {
                        syncPhase = bfInfo.normalizedTime % 1.0f;
                    }
                }
                anim.Play("IdleAnimation", 0, syncPhase);
            }
        }
    }

    void LateUpdate()
    {
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("IdleAnimation"))
            ApplyMicroShift(idleOffsetX, idleOffsetY);
        else if (stateInfo.IsName("SingLeftAnimation"))
            ApplyMicroShift(singLeftOffsetX, singLeftOffsetY);
        else if (stateInfo.IsName("SingDownAnimation"))
            ApplyMicroShift(singDownOffsetX, singDownOffsetY);
        else if (stateInfo.IsName("SingUpAnimation"))
            ApplyMicroShift(singUpOffsetX, singUpOffsetY);
        else if (stateInfo.IsName("SingRightAnimation"))
            ApplyMicroShift(singRightOffsetX, singRightOffsetY);
    }

    void ApplyMicroShift(float offsetX, float offsetY)
    {
        Vector3 shift = new Vector3(offsetX, offsetY, 0f);
        transform.position = originalPosition + shift;
    }

    public void PlaySing(int lane)
    {
        isReadyToIdle = false;
        resetTimer = holdTime;

        string animName = lane == 0 ? "SingLeftAnimation" : lane == 1 ? "SingDownAnimation" : lane == 2 ? "SingUpAnimation" : "SingRightAnimation";
        AnimatorStateInfo currentInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (!currentInfo.IsName(animName)) anim.Play(animName, -1, 0f);
    }

    // ==== MỚI: ĐỊCH CŨNG BIẾT GIA HẠN HƠI THỞ ====
    public void HoldSingAnimation(int lane)
    {
        isReadyToIdle = false;
        resetTimer = holdTime; // Liên tục gia hạn!

        string animName = lane == 0 ? "SingLeftAnimation" : lane == 1 ? "SingDownAnimation" : lane == 2 ? "SingUpAnimation" : "SingRightAnimation";
        AnimatorStateInfo currentInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (!currentInfo.IsName(animName)) anim.Play(animName, -1, 0f);
    }
}