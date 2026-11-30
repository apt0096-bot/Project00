using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 25f;
    public float lifeTime = 3f;

    // [เพิ่ม] เก็บว่าใครเป็นคนยิง เพื่อไม่ให้กระสุนชนเจ้าของ
    private GameObject owner;

    // [เพิ่ม] PlayerController จะเรียกฟังก์ชันนี้ตอนสร้างกระสุน
    public void SetOwner(GameObject shooter)
    {
        owner = shooter;

        // ปิดการชนระหว่างกระสุนกับ collider ทุกตัวของคนยิง
        Collider bulletCol = GetComponent<Collider>();
        foreach (Collider c in shooter.GetComponentsInChildren<Collider>())
        {
            if (bulletCol != null)
                Physics.IgnoreCollision(bulletCol, c);
        }
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    // [เพิ่ม] กันไว้อีกชั้น ถ้ากระสุนเฉียดเจ้าของก็ข้ามไป
    void OnTriggerEnter(Collider other)
    {
        if (owner != null && other.transform.IsChildOf(owner.transform)) return;
    }
}