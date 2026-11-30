using UnityEngine;
using UnityEngine.InputSystem;

public enum MoveState { Idle, Sneak, Walk, Run }

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(BodyHealth))]
[RequireComponent(typeof(TemperatureSystem))]
[RequireComponent(typeof(SanitySystem))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float sneakSpeed = 2f;
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float gravity = -20f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float runDrainPerSecond = 20f;
    public float regenPerSecond = 15f;
    public float regenDelay = 1f;
    public float exhaustRecoverAmount = 25f;

    [Header("Shooting")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public float fireRate = 0.2f;

    [Header("Recoil")]
    public float recoilForce = 4f;
    public float recoilDamping = 10f;
    public float recoilWhileSneak = 0.4f;

    public float CurrentStamina { get; private set; }
    public bool IsExhausted { get; private set; }
    public MoveState CurrentState { get; private set; }

    private CharacterController controller;
    private Camera mainCamera;
    private BodyHealth health;
    private TemperatureSystem temperature;
    private float verticalVelocity;
    private float nextFireTime;
    private float regenTimer;
    private Vector3 recoilVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<BodyHealth>();
        temperature = GetComponent<TemperatureSystem>();
        mainCamera = Camera.main;
        CurrentStamina = maxStamina;
    }

    void Update()
    {
        if (health.IsDead) return;

        Move();
        UpdateStamina();
        Aim();
        Shoot();
    }

    void Move()
    {
        Vector2 input = Vector2.zero;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed) input.y += 1;
            if (kb.sKey.isPressed) input.y -= 1;
            if (kb.dKey.isPressed) input.x += 1;
            if (kb.aKey.isPressed) input.x -= 1;
        }
        input = Vector2.ClampMagnitude(input, 1f);

        bool isMoving = input.sqrMagnitude > 0.01f;
        bool wantSneak = kb != null && kb.leftCtrlKey.isPressed;
        bool wantRun = kb != null && kb.leftShiftKey.isPressed;

        float currentSpeed;
        if (!isMoving)
        {
            CurrentState = MoveState.Idle;
            currentSpeed = 0f;
        }
        else if (wantSneak)
        {
            CurrentState = MoveState.Sneak;
            currentSpeed = sneakSpeed;
        }
        else if (wantRun && !IsExhausted && CurrentStamina > 0f && health.CanRun)
        {
            CurrentState = MoveState.Run;
            currentSpeed = runSpeed;
        }
        else
        {
            CurrentState = MoveState.Walk;
            currentSpeed = walkSpeed;
        }

        currentSpeed *= health.LegSpeedMultiplier * temperature.SpeedMultiplier;

        Vector3 camForward = mainCamera.transform.forward;
        camForward.y = 0;
        camForward.Normalize();
        Vector3 camRight = mainCamera.transform.right;
        camRight.y = 0;
        camRight.Normalize();

        Vector3 move = camForward * input.y + camRight * input.x;

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * currentSpeed;

        // แรงดีด: บวกเข้าไป แล้วค่อยๆ ลดลงจนเป็น 0
        velocity += recoilVelocity;
        recoilVelocity = Vector3.Lerp(recoilVelocity, Vector3.zero, recoilDamping * Time.deltaTime);

        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateStamina()
    {
        if (CurrentState == MoveState.Run)
        {
            CurrentStamina -= runDrainPerSecond * temperature.StaminaDrainMultiplier * Time.deltaTime;
            regenTimer = regenDelay;

            if (CurrentStamina <= 0f)
            {
                CurrentStamina = 0f;
                IsExhausted = true;
            }
        }
        else
        {
            regenTimer -= Time.deltaTime;
            if (regenTimer <= 0f)
            {
                CurrentStamina += regenPerSecond * Time.deltaTime;
                CurrentStamina = Mathf.Min(CurrentStamina, maxStamina);

                if (IsExhausted && CurrentStamina >= exhaustRecoverAmount)
                    IsExhausted = false;
            }
        }
    }

    void Aim()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0, firePoint.position.y, 0));

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 targetPoint = ray.GetPoint(distance);
            Vector3 direction = targetPoint - transform.position;
            direction.y = 0;

            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    void Shoot()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            if (bulletPrefab == null || firePoint == null)
            {
                Debug.LogError("Bullet Prefab หรือ Fire Point ยังว่างอยู่ใน Inspector");
                return;
            }

            // คำนวณแรงดีด (มีตัวแปร force แค่ตัวเดียวในฟังก์ชันนี้)
            float force = recoilForce;
            if (CurrentState == MoveState.Sneak) force *= recoilWhileSneak;
            Vector3 backward = -transform.forward;
            backward.y = 0;
            recoilVelocity += backward.normalized * force;

            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            Bullet b = bullet.GetComponent<Bullet>();
            if (b != null)
                b.SetOwner(gameObject);
            else
                Debug.LogWarning("Bullet Prefab ไม่มีสคริปต์ Bullet ติดอยู่");
        }
    }
}