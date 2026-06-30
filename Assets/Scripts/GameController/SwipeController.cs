using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEngine.UI;

public class SwipeController : MonoBehaviour, IEndDragHandler
{
    [SerializeField] int maxPage;
    int currentPage;
    Vector3 targetPos;
    [SerializeField] Vector3 pageStep;
    [SerializeField] RectTransform levelPagesRect;

    [SerializeField] float tweenTime;
    [SerializeField] Ease tweenType;
    float dragThreshould;
    [SerializeField] Image barImage;
    [SerializeField] Sprite barFirst, barSecond;

    private void Awake() {
        currentPage = 1;
        targetPos = levelPagesRect.localPosition;
        dragThreshould = Screen.width / 15;
        UpdateBar();
    }
    public void Next(){
        if(currentPage < maxPage){
            currentPage++;
            targetPos += pageStep;
            MovePage();
        }
    }

    public void Previous(){
        if(currentPage > 1){
            currentPage--;
            targetPos -= pageStep;
            MovePage();
        }
    }

    void MovePage(){
        levelPagesRect.DOLocalMoveX(targetPos.x, tweenTime, true).SetEase(tweenType);
        UpdateBar();
    }

    public void OnEndDrag(PointerEventData eventData){
        if(Mathf.Abs(eventData.position.x - eventData.pressPosition.x) > dragThreshould){
            if(eventData.position.x > eventData.pressPosition.x) Previous();
            else Next();
        }
        else{
            MovePage();
        }
    }

    void UpdateBar()
    {
        if(currentPage == 1) barImage.sprite = barFirst;
        else barImage.sprite = barSecond;
    }
}
