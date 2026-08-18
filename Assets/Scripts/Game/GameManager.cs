using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public bool IsPaused { get; private set; }
    public float RunTime { get; private set; }
    public Transform PlayerTransform;

    void Awake()
    {
        if (I == null) I = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        ResumeGame();
    }

    void Update()
    {
        if (!IsPaused) RunTime += Time.deltaTime;
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
