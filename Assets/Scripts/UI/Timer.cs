using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public static Timer Instance;
    private void Awake() {
        Instance = this;
    }
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float elapsedTime;

    private void Update() {
        elapsedTime += Time.deltaTime;
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public string GetShowTimer(){
        return timerText.text;
    }

    public int GetTime(){
        return Mathf.FloorToInt(elapsedTime);
    }
}
