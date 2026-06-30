using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    public LData Idx;
    public Button[] buttons;
    public GameObject levelButton;

    private void Awake(){
        Idx.curIndex = 1;
        ButtonToArray();
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < buttons.Length; i++){
            buttons[i].interactable = false;
        }

        for (int i = 0; i <= unlockedLevel; i++){
            buttons[i].interactable = true;
        }
    }

    private void Update() {

        PanelGameText.instance.UpdateAchieve();

        if(!PlayerPrefs.HasKey("ReachedIndex")){
            int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
            for (int i = 1; i < buttons.Length; i++){
                buttons[i].interactable = false;
            }
        }
        // else{
        //     PanelGameText tmp;
        //     tmp.UpdateAchieve(PlayerPrefs.GetInt("ReachedIndex"));
        // }
    }
    public void OpenLevel(int levelId){
        Idx.curIndex = levelId;
        Debug.Log("Level " + levelId + " Accessing");

        StartCoroutine(LoadLevel());
    }

    void ButtonToArray(){
        int childCount = levelButton.transform.childCount;
        buttons = new Button[childCount];
        for (int i = 0; i < childCount; i++){
            buttons[i] = levelButton.transform.GetChild(i).gameObject.GetComponent<Button>();
        }
    }
    IEnumerator LoadLevel(){
        yield return new WaitForSeconds(1f);
        Debug.Log("Level Accessing");
        SceneManager.LoadSceneAsync(1);
    }
}
