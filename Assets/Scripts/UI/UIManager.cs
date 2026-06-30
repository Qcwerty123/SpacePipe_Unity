using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public float fadeTime = 1f;
    public CanvasGroup[] canvasGroup;
    public RectTransform[] rectTransform;
    public List<Button> items = new List<Button>();
    public GameObject levelItems;
    //public Animator transitionAni;

    //public AudioClip popupSFX;
    //public AudioSource audioSource;
    private void Awake() {
        Instance = this;
        ButtonToArray(); 
    }
    // private void Start() {    
    //     audioSource = GetComponent<AudioSource>();
    // }
    private void Start() {
        StartCoroutine(Delay(1f));
        PanelFadeIn(3);
    }
    public void PanelFadeIn(int idx){
        canvasGroup[idx].alpha = 0f;
        rectTransform[idx].transform.localPosition = new Vector3(0f, -3900f, 0f);
        rectTransform[idx].DOAnchorPos(new Vector2(0f, 0f), fadeTime, false).SetEase(Ease.InOutSine).SetUpdate(true);
        canvasGroup[idx].DOFade(1f, fadeTime).SetUpdate(true);
        if(idx == 2) StartCoroutine(ItemsAnimation());
    }

    public void PanelFadeOut(int idx){    
        canvasGroup[idx].alpha = 1f;
        rectTransform[idx].transform.localPosition = new Vector3(0f, 0f, 0f);
        rectTransform[idx].DOAnchorPos(new Vector2(0f, -3900f), fadeTime, false).SetEase(Ease.InOutQuint).SetUpdate(true);
        canvasGroup[idx].DOFade(0f, fadeTime).SetUpdate(true);
    }

    public void ButtonFadeOut(int idx){
        int sign = 1;
        if(idx < 0) {
            sign = -1;
            idx *= sign;
        }     
        canvasGroup[idx].alpha = 1f;
        if (sign < 0) {
            rectTransform[idx].transform.localPosition = new Vector3(0f, 0f, 0f);
            rectTransform[idx].DOAnchorPos(new Vector2(0f, -1000f), fadeTime, false).SetEase(Ease.InOutQuint).SetUpdate(true);
        }
        else{
            rectTransform[idx].transform.localPosition = new Vector3(0f, 0f, 0f);
            rectTransform[idx].DOAnchorPos(new Vector2(0f, 1000f), fadeTime, false).SetEase(Ease.InOutQuint).SetUpdate(true);
        }
        canvasGroup[idx].DOFade(0, fadeTime).SetUpdate(true);
    }
    public void ButtonFadeIn(int idx){
        int sign = 1;
        if(idx < 0) {
            sign = -1;
            idx *= sign;
        }     
        canvasGroup[idx].alpha = 0f;
        if (sign <= 0) {
            rectTransform[idx].transform.localPosition = rectTransform[idx].transform.localPosition - new Vector3(0f, 400f, 0f);
            rectTransform[idx].DOAnchorPos(new Vector2(0f, 0f), fadeTime, false).SetEase(Ease.InOutQuint);
        }
        else{
            rectTransform[idx].transform.localPosition = new Vector3(-200f, -200f, 0f);
            rectTransform[idx].DOAnchorPos(new Vector2(-200f, 200f), fadeTime, false).SetEase(Ease.InOutQuint).SetUpdate(true);
        }
        canvasGroup[idx].DOFade(1, fadeTime).SetUpdate(true);
    }

    IEnumerator ItemsAnimation(){

        foreach (var item in items){
            item.transform.localScale = Vector3.zero;
        }
        yield return new WaitForSeconds(1f);        
        foreach (var item in items){
            //audioSource.PlayOneShot(popupSFX);
            item.transform.DOScale(1f, fadeTime).SetEase(Ease.OutBack);
            yield return new WaitForSeconds(0.1f);
        }
    }

    public void ItemsFadeOut(){
        StartCoroutine(ItemsFadeOutAnimation());
    }
    IEnumerator ItemsFadeOutAnimation(){
        foreach (var item in items){
            item.transform.localScale = Vector3.one;
        }
        foreach (var item in items){
            //audioSource.PlayOneShot(popupSFX);
            item.transform.DOScale(0f, fadeTime).SetEase(Ease.OutExpo);
            yield return new WaitForSeconds(0.05f);
        }
    }

    public void ScaleUP(int idx){
        canvasGroup[idx].alpha = 0f;
        rectTransform[idx].transform.localScale = Vector3.zero;
        rectTransform[idx].DOScale(new Vector3(1f, 1f, 1f) , fadeTime - 0.5f).SetEase(Ease.InBack).SetUpdate(true);
        canvasGroup[idx].DOFade(1f, fadeTime).SetUpdate(true);
    }

    public void ScaleDown(int idx){
        canvasGroup[idx].alpha = 1f;
        rectTransform[idx].transform.localScale = Vector3.one;
        rectTransform[idx].DOScale(Vector3.zero , fadeTime).SetEase(Ease.OutQuint).SetUpdate(true);
        canvasGroup[idx].DOFade(0f, fadeTime).SetUpdate(true);
    }
    IEnumerator Delay(float t){
        yield return new WaitForSeconds(t);
    }

    void ButtonToArray(){
        int childCount = levelItems.transform.childCount;
        items = new List<Button>();
        for (int i = 0; i < childCount; i++){
            items.Add(levelItems.transform.GetChild(i).gameObject.GetComponent<Button>());
        }
    }
}
