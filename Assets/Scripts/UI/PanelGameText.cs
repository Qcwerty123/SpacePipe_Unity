using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using TMPro.Examples;

public class PanelGameText : MonoBehaviour
{
    public static PanelGameText instance;
    private void Awake() {
        instance = this;
    }
    public TextMeshProUGUI _playingLevel;
    public TextMeshProUGUI _showWinLevel;
    public TextMeshProUGUI _highestLevel;
    public TextMeshProUGUI _timePlayed;
    public TextMeshProUGUI _playedScore;
    public TextMeshProUGUI _highScore;

    private void Start() {
        UpdateAchieve();
    }
    public void UpdateAchieve(){
        string tmp = PlayerPrefs.GetInt("ReachedIndex", 1).ToString();
        string tmp1 = PlayerPrefs.GetInt("HighScore", 0).ToString();
        _highestLevel.text = "Current Level: " + tmp;
        _highScore.text = "< " + tmp1 + " >";
    }

    public void UpdateLevelInGame(int temp){
        _playingLevel.text = "Level:" + temp.ToString();
    }

    public void ShowPlayingLevel(int temp){
        
        _showWinLevel.text = "Level:" + temp.ToString();
    }

    public void ShowTimer(string tmp){
        _timePlayed.text = "Time:" + tmp;
    }

    public void ShowScore(){
        int score = Score.Instance.GetScore();
        _playedScore.text = "Score:" + score.ToString();
        //DOTweenModuleUI.DOText(_playedScore, score.ToString(), 0.5f, true, ScrambleMode.Numerals, "0123456789");
    }
}
