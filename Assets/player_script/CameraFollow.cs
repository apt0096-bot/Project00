using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;                              // ตัวที่กล้องจะตาม (Player)
    public Vector3 offset = new Vector3(-10f, 12f, -10f); // ระยะกล้องห่างจากผู้เล่น
    public float smoothSpeed = 8f;                        // ความนุ่มนวลของกล้อง

    // [เพิ่ม] มุมกล้องที่ล็อกไว้ จะไม่หมุนตามอะไรทั้งนั้น
    public Vector3 fixedRotation = new Vector3(50f, 45f, 0f);

    void Awake()
    {
        // [เพิ่ม] ถ้าลืมย้ายกล้องออกจาก Player สคริปต์จะแยกกล้องออกให้เอง
        transform.SetParent(null);
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // [เพิ่ม] ล็อกมุมกล้องไว้ทุกเฟรม
        transform.rotation = Quaternion.Euler(fixedRotation);
    }
}