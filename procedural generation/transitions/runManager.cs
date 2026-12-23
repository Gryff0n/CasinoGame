using UnityEngine;
using System.Collections.Generic;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance;

    // Exemple de données persistantes
    public int currentFloor = 1;
    public int playerHealth = 100;
    public List<string> inventory = new List<string>();
    public float runStartTime;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persiste entre les scènes
            runStartTime = Time.time;
        }
        else
        {
            Destroy(gameObject); // Évite les doublons
        }
    }

    public void AdvanceFloor()
    {
        currentFloor++;
    }

    public void ResetRun()
    {
        currentFloor = 1;
        playerHealth = 100;
        inventory.Clear();
        runStartTime = Time.time;
    }
}
