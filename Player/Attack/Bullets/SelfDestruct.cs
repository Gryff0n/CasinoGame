using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDestruct : MonoBehaviour
{
    // Variable for time to destruct target
    [SerializeField] private float timeToDestruct = 5f;
    
    // Called when awake
    private void Awake()
    {
        StartCoroutine(_SelfDestructCoroutine());
    }

    // Public function to destroy an object
    public void SelfDestructFunction(GameObject target)
    {
        Destroy(target);
    }

    // Coroutine to destroy object after a given time
    private IEnumerator _SelfDestructCoroutine()
    {
        yield return new WaitForSeconds(timeToDestruct);
        SelfDestructFunction(gameObject);
    }
}
