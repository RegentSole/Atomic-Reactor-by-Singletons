using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// TimerService.cs
public class TimerService : MonoBehaviour
{
    private static TimerService instance;
    public static TimerService Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("TimerService");
                instance = go.AddComponent<TimerService>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    public void StartTimer(float duration, System.Action onComplete)
    {
        StartCoroutine(TimerCoroutine(duration, onComplete));
    }

    private IEnumerator TimerCoroutine(float duration, System.Action onComplete)
    {
        yield return new WaitForSeconds(duration);
        onComplete?.Invoke();
    }
}
