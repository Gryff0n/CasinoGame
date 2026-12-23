using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    public Transform target;         // The target the projectile will home towards
    public float speed = 6f;         // Speed of the projectile
    public float homingAngle = 45;

    private Vector3 initialTargetDirection;
    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            if (target != null)
            {
                initialTargetDirection = (target.position - transform.position).normalized;
                transform.up = initialTargetDirection;
            }
        }
        StartCoroutine(SelfDestroy());
    }
    
    void Update()
    {
        if (target != null)
        {
            Vector3 currentDirectionToTarget = (target.position - transform.position).normalized;
            float angleToInitialDirection = Vector3.Angle(initialTargetDirection, currentDirectionToTarget);

            if (angleToInitialDirection < homingAngle / 2)
            {
                transform.up = Vector3.Lerp(transform.up, currentDirectionToTarget, Time.deltaTime * speed*5f).normalized;
            }
        }

        // Move the projectile forward
        transform.position += transform.up * speed * Time.deltaTime;
    }
    private IEnumerator SelfDestroy()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}