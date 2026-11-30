using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SanityVisualEffect : MonoBehaviour
{
    public SanitySystem sanity; // ลาก Player มาใส่
    public Volume volume;       // ลาก Global Volume มาใส่

    private DepthOfField dof;
    private Vignette vignette;

    void Start()
    {
        if (volume.profile.TryGet(out dof))
        {
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianMaxRadius.Override(1.5f);
            dof.active = true;
        }
        volume.profile.TryGet(out vignette);
    }

    void Update()
    {
        // t = 0 ตอนสติยังดี, t = 1 ตอนสติ 0
        float t = 1f - Mathf.Clamp01(sanity.Sanity01 / sanity.blurStart);

        if (dof != null)
        {
            // ยิ่ง t สูง ระยะเริ่มเบลอยิ่งใกล้ ภาพเบลอทั้งจอ
            dof.gaussianStart.Override(Mathf.Lerp(60f, 0f, t));
            dof.gaussianEnd.Override(Mathf.Lerp(90f, 10f, t));
        }

        if (vignette != null)
            vignette.intensity.Override(t * 0.5f); // ขอบจอมืดขึ้น
    }
}