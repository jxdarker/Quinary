using UnityEngine;

public class TrackingBulletEntity : BulletEntity
{
    public Transform target;
    public float speed = 5f;
    public float maxAngularSpeed = 120f;  // 每秒最大旋轉角度

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (target == null)
            return;

        // 計算目標方向
        Vector2 direction = (Vector2)target.position - rb.position;
        direction.Normalize();

        // 計算當前朝向與目標方向的角度差
        float currentRotation = rb.rotation;
        float targetRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        float rotationDifference = Mathf.DeltaAngle(currentRotation, targetRotation);

        // 限制單幀旋轉角度（根據最大角速度）
        float maxRotationThisFrame = maxAngularSpeed * Time.fixedDeltaTime;
        float rotationStep = Mathf.Clamp(rotationDifference, -maxRotationThisFrame, maxRotationThisFrame);

        // 應用旋轉
        float newRotation = currentRotation + rotationStep;
        rb.rotation = newRotation;

        // 根據當前朝向移動
        Vector2 moveDirection = new Vector2(Mathf.Sin(newRotation * Mathf.Deg2Rad), -Mathf.Cos(newRotation * Mathf.Deg2Rad));
        rb.linearVelocity = moveDirection * speed;
    }
}
