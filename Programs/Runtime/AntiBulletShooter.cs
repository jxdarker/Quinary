using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AntiBulletShooter : MonoBehaviour
{
    public GameObject Bullet;
    public float Speed;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Projectile") && !other.gameObject.GetComponent<AntiBulletEntity>())
        {
            var projectile = Instantiate(Bullet, transform.position, Quaternion.identity);
            projectile.GetComponent<Rigidbody2D>().linearVelocity = CalculateLaunchSpeed(other.gameObject.transform.position, other.gameObject.GetComponent<Rigidbody2D>().linearVelocity, transform.position);
        }
    }
    Vector3 CalculateLaunchSpeed(Vector3 targetPos, Vector3 targetVel, Vector3 interceptorPos)
    {
        // �p��۹��m�V�q
        Vector3 relativePosition = targetPos - interceptorPos;

        // �p��ɶ� t
        float a = Vector3.Dot(targetVel, targetVel) - Speed * Speed;
        float b = 2 * Vector3.Dot(relativePosition, targetVel);
        float c = Vector3.Dot(relativePosition, relativePosition);

        float discriminant = b * b - 4 * a * c;

        // �P�_�O�_����Ƹ�
        if (discriminant < 0)
        {
            Debug.Log("�L�k�l�W�ؼСA�ϥγ̵u�Z������V�o�g");
            return relativePosition.normalized * Speed;  // �L�k�l�W�ɡA�V�ؼФ�V�o�g
        }

        // �p��̦��i��Ѫ��ɶ� t
        float t1 = (-b + Mathf.Sqrt(discriminant)) / (2 * a);
        float t2 = (-b - Mathf.Sqrt(discriminant)) / (2 * a);

        // ��ܥ�����
        float t = Mathf.Min(t1, t2) > 0 ? Mathf.Min(t1, t2) : Mathf.Max(t1, t2);

        if (t < 0)
        {
            Debug.Log("�L���ѡA�L�k�d�I�ؼСA�ϥγ̵u�Z������V�o�g");
            return relativePosition.normalized * Speed;
        }

        // �w���ؼЦ�m
        Vector3 futurePosition = targetPos + targetVel * t;

        // �p��Ͼɼu�o�g��V
        Vector3 launchDirection = (futurePosition - interceptorPos).normalized;
        return launchDirection * Speed;
    }
}
