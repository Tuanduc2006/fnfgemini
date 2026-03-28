using UnityEngine;

public class SnowManager : MonoBehaviour
{
    [Header("Setup Cơ Bản")]
    public ParticleSystem snowParticleSystem;
    public Material snowMaterial;
    public float baseSnowfallRate = 50f;

    [Header("Hiển Thị (Kích thước & Lớp)")]
    public float snowSize = 0.15f;
    public int sortingOrder = 50;

    [Header("Gió & Độ Trong Suốt")]
    [Range(0f, 1f)]
    public float snowOpacity = 0.4f;
    public float windSpeed = 2.5f;

    [Header("Tốc Độ")]
    public float currentSpeedMultiplier = 1f;

    void Start()
    {
        if (snowParticleSystem == null) snowParticleSystem = GetComponent<ParticleSystem>();

        if (snowParticleSystem != null)
        {
            SetupParticleSystem();
        }
    }

    void SetupParticleSystem()
    {
        // ==== MỚI: Bắt Unity dừng thả tuyết để cài đặt lại từ đầu ====
        snowParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (snowMaterial != null)
        {
            var rendererModule = snowParticleSystem.GetComponent<ParticleSystemRenderer>();
            rendererModule.material = snowMaterial;
            rendererModule.sortingOrder = sortingOrder;
        }

        var mainModule = snowParticleSystem.main;

        mainModule.loop = true;
        mainModule.prewarm = true;

        mainModule.startColor = Color.white;
        mainModule.startSize = snowSize;
        mainModule.gravityModifier = 0.1f;
        mainModule.simulationSpace = ParticleSystemSimulationSpace.World;

        mainModule.startLifetime = 5f;
        mainModule.startSpeed = 1f;

        var rotationOverLifetime = snowParticleSystem.rotationOverLifetime;
        rotationOverLifetime.enabled = true;
        rotationOverLifetime.z = new ParticleSystem.MinMaxCurve(0, 360);

        var shapeModule = snowParticleSystem.shape;
        shapeModule.shapeType = ParticleSystemShapeType.Box;

        shapeModule.scale = new Vector3(40f, 1f, 1f);
        transform.position = new Vector3(-5f, 7f, 0);
        transform.rotation = Quaternion.Euler(90, 0, 0);

        var velocityModule = snowParticleSystem.velocityOverLifetime;
        velocityModule.enabled = true;
        velocityModule.x = new ParticleSystem.MinMaxCurve(windSpeed);

        SetupColorFade();
        SetSnowfallRate(baseSnowfallRate);

        // ==== MỚI: Sau khi cài Prewarm xong thì mới cho Play! ====
        snowParticleSystem.Play();
    }

    void SetupColorFade()
    {
        var colorOverLifetime = snowParticleSystem.colorOverLifetime;
        colorOverLifetime.enabled = true;

        Gradient gradient = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[2];
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];

        colorKeys[0] = new GradientColorKey(Color.white, 0.0f);
        colorKeys[1] = new GradientColorKey(Color.white, 1.0f);

        alphaKeys[0] = new GradientAlphaKey(snowOpacity, 0.0f);
        alphaKeys[1] = new GradientAlphaKey(0.0f, 1.0f);

        gradient.SetKeys(colorKeys, alphaKeys);
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);
    }

    void Update()
    {
        SetSnowfallRate(baseSnowfallRate * currentSpeedMultiplier);
    }

    void SetSnowfallRate(float rate)
    {
        var emissionModule = snowParticleSystem.emission;
        emissionModule.rateOverTime = new ParticleSystem.MinMaxCurve(rate);
    }
}