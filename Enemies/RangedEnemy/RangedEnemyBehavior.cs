using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Pathfinding;

public class RangedEnemyBehavior : MonoBehaviour
{
    // References

    public AIPath aiPath;
    private AIDestinationSetter aIDestinationSetter;
    private GameObject player;

    // Shoot

    private bool canShoot = true;
    public float shootCooldown;
    public GameObject projectilePrefab;
    // Speed

    public float fleeSpeed, chaseSpeed;

    // Distances for behavior

    public float fleeDistance, maxShootDistance;
    public bool isShooting = false;

    // Flee Point

    public Transform fleePoint;
    public float pointMoveSpeed;

    // Events 

    public UnityEvent onShoot, stopShoot;

    void Start()
    {
        aIDestinationSetter = GetComponent<AIDestinationSetter>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        fleePoint.position = transform.position;
        float distance = Vector3.Distance(transform.position, player.transform.position);
        if(distance > fleeDistance && distance < maxShootDistance)
        {
            Shoot();
        }
        else if(distance > fleeDistance && distance > maxShootDistance)
        {
            ChasePlayer();
        }
        else if(distance < fleeDistance)
        {
            FleeFromPlayer();
        }
    }

    void ChasePlayer()
    {
        aiPath.maxSpeed = chaseSpeed;
        fleePoint.position = transform.position;
        stopShoot.Invoke();
        aIDestinationSetter.target = player.transform;
    }

    void FleeFromPlayer()
    {
        aiPath.maxSpeed = fleeSpeed;
        FleePoint();
        stopShoot.Invoke();
        aIDestinationSetter.target = fleePoint;
    }

    void Shoot()
    {
        fleePoint.position = transform.position;
        isShooting = true;
        onShoot.Invoke();
        if (canShoot)
        {
            Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            StartCoroutine(ShootingCooldown());
        }
    }

    void FleePoint()
    {
        float fleePointDistance = Vector3.Distance(fleePoint.position, transform.position);
        float playerDistance = Vector3.Distance(transform.position, player.transform.position);

        Vector3 direction = (transform.position - player.transform.position).normalized;
        fleePoint.position += direction * pointMoveSpeed * Time.deltaTime;
        
    }

    private IEnumerator ShootingCooldown()
    {
        canShoot = false;
        yield return new WaitForSeconds(1.2f);
        canShoot = true;
    }
}   
