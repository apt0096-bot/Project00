using UnityEngine;

public class SanitySystem : MonoBehaviour
{
    [Header("ค่าสติ")]
    public float maxSanity = 100f;

    [Header("สติลดจากอะไร (หน่วย/วินาที)")]
    public float darkDrain = 2f;               // อยู่ในความมืด
    public float coldDrain = 1.5f;             // ตัวหนาว
    public float injuryDrainPerPoint = 0.4f;   // บาดเจ็บที่ยังไม่รักษา ต่อ 1 แต้ม
    public float torsoExtraDrain = 1.5f;       // ลำตัวบาดเจ็บ สติลดไวเป็นพิเศษ (ต่อครั้งที่โดน)

    [Header("ฟื้นตัว")]
    public float safeRegen = 0.5f; // ไม่มีอะไรทำให้สติลด ก็ฟื้นช้าๆ

    [Header("ผลของสติต่ำ")]
    public float blurStart = 0.5f;          // สติต่ำกว่า 50% ภาพเริ่มเบลอ
    public float minHealChance = 0.4f;      // สติ 0 รักษาสำเร็จแค่ 40%
    public float lowSanityInjuryBoost = 1f; // สติต่ำ แผลทำให้สติลดแรงขึ้น (ได้สูงสุด +100%)

    public float CurrentSanity { get; private set; }
    public float Sanity01 => CurrentSanity / maxSanity; // 0 ถึง 1

    private int darkZoneCount;
    private BodyHealth health;
    private TemperatureSystem temperature;

    void Awake()
    {
        health = GetComponent<BodyHealth>();
        temperature = GetComponent<TemperatureSystem>();
        CurrentSanity = maxSanity;
    }

    public void EnterDark() { darkZoneCount++; }
    public void ExitDark()  { darkZoneCount = Mathf.Max(0, darkZoneCount - 1); }
    public bool InDarkness => darkZoneCount > 0;

    // โอกาสรักษาสำเร็จ: สติเต็ม = 100%, สติ 0 = minHealChance
    public float HealSuccessChance => Mathf.Lerp(minHealChance, 1f, Sanity01);

    void Update()
    {
        if (health.IsDead) return;

        float drain = 0f;

        if (InDarkness) drain += darkDrain;
        if (temperature.IsCold) drain += coldDrain;

        // แผลยิ่งสติต่ำ ยิ่งกระทบแรง (วงจรเลวร้าย)
        float injuryBoost = 1f + (1f - Sanity01) * lowSanityInjuryBoost;
        drain += health.TotalDamagePoints * injuryDrainPerPoint * injuryBoost;
        drain += health.TorsoDamage * torsoExtraDrain;

        // ตัวหนาวอยู่ สติลดเร็วขึ้นอีก
        drain *= temperature.SanityDrainMultiplier;

        if (drain > 0f)
            CurrentSanity -= drain * Time.deltaTime;
        else
            CurrentSanity += safeRegen * Time.deltaTime;

        CurrentSanity = Mathf.Clamp(CurrentSanity, 0f, maxSanity);
    }
}