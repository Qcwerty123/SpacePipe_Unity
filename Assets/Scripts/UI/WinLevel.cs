using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLevel : MonoBehaviour
{
    [SerializeField] public GameObject _winPopUP;
    [SerializeField] public GameObject _darkPanel;
    
    //public LData _data;


    //public int _isStop=0;
    public void CallWinPopup(){
        Debug.Log("WIN LEVEL!!!");
        _winPopUP.SetActive(true);
        _darkPanel.SetActive(true);
        UIManager.Instance.PanelFadeIn(1);
        UIManager.Instance.ButtonFadeIn(2);
        Time.timeScale = 0;
    }

    public void Home(){
        SceneManager.LoadSceneAsync(0);
        Time.timeScale = 1;
    }

    public void Restart(){
        GameManager.Instance.Restart();
        SceneManager.LoadSceneAsync(1);
        Time.timeScale = 1;
    }

    public void NextLevel(){
        _winPopUP.SetActive(false);
        _darkPanel.SetActive(false);
        Time.timeScale = 1;
    }

    // public int GetDelaySignal(){
    //     return _isStop;
    // }
}
