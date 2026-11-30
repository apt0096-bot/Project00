using UnityEngine;

public class TemperatureSystem : MonoBehaviour
{
    [Header("ค่าความอบอุ่น (100 = อุ่นปกติ, 0 = หนาวสุด)")]
    public float maxWarmth = 100f;
    public float coldThreshold = 50f;       // ต่ำกว่านี้ถือว่า "หนาว"
    public float coldDrainPerSecond = 3f;   // อยู่ในโซนหนาวแล้วลดเท่าไหร่/วินาที
    public float warmRegenPerSecond = 8f;   // อยู่ในโซนอุ่นแล้วฟื้นเท่าไหร่/วินาที
    public float naturalRegenPerSecond = 0.5f; // อยู่ที่ธรรมดาฟื้นช้าๆ

    [Header("ผลของความหนาว (ตอนหนาวสุด)")]
    public float minSpeedMultiplier = 0.7f;        // เดินช้าลงเหลือ 70%
    public float maxStaminaDrainMultiplier = 1.5f; // stamina หมดเร็วขึ้น 1.5 เท่า
    public float maxSanityDrainMultiplier = 1.5f;  // สติลดเร็วขึ้น 1.5 เท่า

    [Header("ลำตัวบาดเจ็บ")]
    public float torsoColdPenalty = 0.5f; // ลำตัวโดนแต่ละครั้ง ความหนาวเข้าเร็วขึ้น +50%

    public float CurrentWarmth { get; private set; }

    private int coldZoneCount;
    private int warmZoneCount;
    private BodyHealth health;

    void Awake()
    {
        health = GetComponent<BodyHealth>();
        CurrentWarmth = maxWarmth;
    }

    // โซนเรียกใช้ฟังก์ชันพวกนี้ (ใช้ตัวนับ กันกรณีโซนซ้อนกัน)
    public void EnterColdZone() { coldZoneCount++; }
    public void ExitColdZone()  { coldZoneCount = Mathf.Max(0, coldZoneCount - 1); }
    public void EnterWarmZone() { warmZoneCount++; }
    public void ExitWarmZone()  { warmZoneCount = Mathf.Max(0, warmZoneCount - 1); }

    public bool IsCold => CurrentWarmth < coldThreshold;

    // ความหนาวรุนแรงแค่ไหน 0 = ไม่หนาว, 1 = หนาวสุด
    public float ColdSeverity => IsCold ? 1f - (CurrentWarmth / coldThreshold) : 0f;

    // ตัวคูณที่สคริปต์อื่นเอาไปใช้
    public float SpeedMultiplier => Mathf.Lerp(1f, minSpeedMultiplier, ColdSeverity);
    public float StaminaDrainMultiplier => Mathf.Lerp(1f, maxStaminaDrainMultiplier, ColdSeverity);
    public float SanityDrainMultiplier => Mathf.Lerp(1f, maxSanityDrainMultiplier, ColdSeverity);

    void Update()
    {
        if (health != null && health.IsDead) return;

        if (warmZoneCount > 0)
        {
            // โซนอุ่นสำคัญกว่าโซนหนาว
            CurrentWarmth += warmRegenPerSecond * Time.deltaTime;
        }
        else if (coldZoneCount > 0)
        {
            float torsoMultiplier = 1f + (health != null ? health.TorsoDamage * torsoColdPenalty : 0f);
            CurrentWarmth -= coldDrainPerSecond * torsoMultiplier * Time.deltaTime;
        }
        else
        {
            CurrentWarmth += naturalRegenPerSecond * Time.deltaTime;
        }

        CurrentWarmth = Mathf.Clamp(CurrentWarmth, 0f, maxWarmth);
    }
}