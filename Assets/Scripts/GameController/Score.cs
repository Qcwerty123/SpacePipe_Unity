using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score Instance;

    private void Awake() {
        Instance = this;
    }

    int score = 0;
    int highscore = 0;

    private void Start()
    {
        highscore = PlayerPrefs.GetInt("HighScore", 0);
    }
    public int GetScore(){
        int tmp1 = GameManager.Instance.GetClickedCount();
        int tmp2 = Timer.Instance.GetTime();
        score = 1000 * (1 + (tmp1 % 100)/10) - tmp1 / 100 - tmp2 * 2;
        if(highscore < score){
            PlayerPrefs.SetInt("HighScore", score);
        }
        Debug.Log("Your Score: " + score);
        return score;
    }

}
