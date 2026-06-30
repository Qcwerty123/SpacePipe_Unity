using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    bool IsWinOpen = false;
    public void Pause(){
        pauseMenu.SetActive(true);
        if(Time.timeScale == 0) IsWinOpen = true;
        Time.timeScale = 0;
    }

    public void Home(){
        SceneManager.LoadSceneAsync(0);
        Time.timeScale = 1;
    }

    public void Resume(){
        //pauseMenu.SetActive(false);
        if(!IsWinOpen) Time.timeScale = 1;
    }

    public void Restart(){
        SceneManager.LoadSceneAsync(1);
        Time.timeScale = 1;
    }
    IEnumerator Delay(){
        yield return new WaitForSeconds(1f);
    }
}
