using System;
using UnityEngine;

public enum BodyPart { Head, Torso, Arms, Legs }

public class BodyHealth : MonoBehaviour
{
    [Header("รับความเสียหายได้กี่ครั้ง")]
    public int maxHeadHits = 1;
    public int maxTorsoHits = 2;
    public int maxArmHits = 3;
    public int maxLegHits = 3;

    [Header("เงื่อนไขตาย")]
    public int deathTotalPoints = 3; // แขน+ขา+ลำตัว รวมกันถึงเท่านี้แล้วตาย

    [Header("ผลของขาที่บาดเจ็บ")]
    // index = จำนวนครั้งที่ขาโดน (0 = ปกติ)
    public float[] legSpeedMultipliers = { 1f, 0.75f, 0.5f, 0.3f };
    public int legHitsToStopRunning = 2; // ขาโดนถึงเท่านี้ วิ่งไม่ได้

    public int HeadDamage { get; private set; }
    public int TorsoDamage { get; private set; }
    public int ArmDamage { get; private set; }
    public int LegDamage { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<BodyPart> OnDamaged;
    public event Action OnDied;

    private SanitySystem sanity;

    void Awake()
    {
        sanity = GetComponent<SanitySystem>();
    }

    // แต้มความเสียหายรวม (ไม่นับหัว)
    public int TotalDamagePoints => TorsoDamage + ArmDamage + LegDamage;

    public bool ArmsInjured => ArmDamage > 0;
    public bool CanCarryLargeItems => !ArmsInjured;
    public bool IsDraggingWithHands => ArmsInjured;
    public bool CanRun => LegDamage < legHitsToStopRunning;
    public float LegSpeedMultiplier =>
        legSpeedMultipliers[Mathf.Min(LegDamage, legSpeedMultipliers.Length - 1)];

    public void TakeDamage(BodyPart part, int amount = 1)
    {
        if (IsDead) return;

        switch (part)
        {
            case BodyPart.Head:  HeadDamage  = Mathf.Min(HeadDamage + amount, maxHeadHits); break;
            case BodyPart.Torso: TorsoDamage = Mathf.Min(TorsoDamage + amount, maxTorsoHits); break;
            case BodyPart.Arms:  ArmDamage   = Mathf.Min(ArmDamage + amount, maxArmHits); break;
            case BodyPart.Legs:  LegDamage   = Mathf.Min(LegDamage + amount, maxLegHits); break;
        }

        OnDamaged?.Invoke(part);
        CheckDeath();
    }

    // รักษา: คืน true ถ้าสำเร็จ (สติต่ำ = มีโอกาสล้มเหลว)
    public bool Heal(BodyPart part, int amount = 1)
    {
        if (IsDead || part == BodyPart.Head) return false;

        float chance = sanity != null ? sanity.HealSuccessChance : 1f;
        if (UnityEngine.Random.value > chance) return false;

        switch (part)
        {
            case BodyPart.Torso: TorsoDamage = Mathf.Max(TorsoDamage - amount, 0); break;
            case BodyPart.Arms:  ArmDamage   = Mathf.Max(ArmDamage - amount, 0); break;
            case BodyPart.Legs:  LegDamage   = Mathf.Max(LegDamage - amount, 0); break;
        }
        return true;
    }

    void CheckDeath()
    {
        bool headDead  = HeadDamage >= maxHeadHits;
        bool torsoDead = TorsoDamage >= maxTorsoHits;
        bool totalDead = TotalDamagePoints >= deathTotalPoints;

        if (headDead || torsoDead || totalDead)
        {
            IsDead = true;
            OnDied?.Invoke();
            Debug.Log("ผู้เล่นตายแล้ว");
        }
    }
}