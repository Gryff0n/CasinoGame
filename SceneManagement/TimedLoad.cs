using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class TimedLoad : MonoBehaviour
{
    public string gameSceneName = "Win";
    public float duration;
    void Start()
    {
        StartCoroutine(TimerLoad());
    }
    IEnumerator TimerLoad()
    {
        yield return new WaitForSeconds(duration);
        SceneManager.LoadScene(gameSceneName);
    }
}

