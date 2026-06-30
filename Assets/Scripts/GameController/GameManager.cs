using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private LevelData[] _level;
    [SerializeField] private Pipe _cellPrefab;
    [SerializeField] public int levelIndex;
    [SerializeField] public WinLevel _winLevel;

    public GameObject gameObj;

    public LData _index;
    private bool hasGameFinished = false;
    private Pipe[,] pipes;
    public int clickedCount = 0;
    public float _size;
    [SerializeField] public float _constRow, _constCol;
    private List<Pipe> startPipes;

    private void Awake() {
        Instance = this;
        levelIndex = _index.curIndex;
        
    }

    private void Start() {
        _size = CheckSize() - 0.5f;
        SpawnLevel();
    }

    private void DeleteLevel(){
        for (int i = 0; i < _level[levelIndex-1].Row; i++)
        {
            for (int j = 0; j < _level[levelIndex-1].Col; j++)
            {
                pipes[i, j].DeleteOldCell();
                hasGameFinished = false;
            }
        }
    }
    private void SpawnLevel()
    {
        StartCoroutine(Delay(0.5f));
        //Debug.Log("Hello");
        //Debug.Log("Level " + levelIndex);
        PanelGameText.instance.UpdateLevelInGame(levelIndex);
        //PanelGameText.instance.UpdateAchieve();

        pipes = new Pipe[_level[levelIndex].Row, _level[levelIndex].Col];
        startPipes = new List<Pipe>();

        for (int i = 0; i < _level[levelIndex].Row; i++)
        {
            for (int j = 0; j < _level[levelIndex].Col; j++)
            {               
                float rangeR = _level[levelIndex].Row * 0.5f;
                float rangeC = _level[levelIndex].Col * 0.5f;
                Vector2 spawnPos = new Vector2(j - rangeR - _constRow, i - rangeC - _constCol); //0.27,0.38 0.29,0.30
                spawnPos += new Vector2(0.5f, 0.5f);
                //Vector2 spawnPos = new Vector2(j + 0.5f, i + 0.5f);
                Pipe tempPipe = Instantiate(_cellPrefab);
                
                tempPipe.transform.position = spawnPos;
                //tempPipe.transform.parent = gameObject.transform;
    
                tempPipe.Init(_level[levelIndex].Data[i * _level[levelIndex].Col + j]);
                pipes[i, j] = tempPipe;     
                pipes[i, j].transform.localScale = Vector3.zero;     
                //Debug.Log(i + ", " + j + " - " + pipes[i, j].PipeType); 
                if (tempPipe.PipeType == 1)
                {
                    startPipes.Add(tempPipe);
                }
                
            }
        }

        Camera.main.orthographicSize = 5f - _size;
        gameObj.transform.localScale -= new Vector3(0.2f * _size, 0.2f * _size, 0f); 
        //Mathf.Max(_level[levelIndex].Row, _level[levelIndex].Col) + -0.5f;
        // Vector3 cameraPos = Camera.main.transform.position;
        // //cameraPos.x = _level[levelIndex].Col * 0.5f;
        // cameraPos.x = - 0.27f;
        // //cameraPos.y = _level[levelIndex].Row * 0.5f;
        // cameraPos.y = - 0.38f;
        // Camera.main.transform.position = cameraPos;

        StartCoroutine(ItemsAnimation());
    }

    IEnumerator ItemsAnimation(){
        yield return new WaitForSeconds(0.1f);

        for (int i = _level[levelIndex].Row - 1; i >= 0; i--)
        {
            for (int j = _level[levelIndex].Col - 1; j >= 0; j--)
            {               
                pipes[i, j].transform.DOScale(1f, 0.7f).SetEase(Ease.OutBack);
                   
            }
            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(0.05f);
        StartCoroutine(ShowHint());
    }

    private void Update()
    {
        if (hasGameFinished) return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos += new Vector3(_level[levelIndex].Row * 0.5f + _constRow, _level[levelIndex].Col * 0.5f + _constCol, 0f);
        
        int row = Mathf.FloorToInt(mousePos.y);
        int col = Mathf.FloorToInt(mousePos.x);
        if (row < 0 || col < 0) return;
        if (row >= _level[levelIndex].Row) return;
        if (col >= _level[levelIndex].Col) return;

        if (Input.GetMouseButtonDown(0))
        {
            if(!pipes[row, col].IsClicked) {
                clickedCount++; 
                pipes[row, col].IsClicked = true;
            }
            pipes[row, col].UpdateInput();
            StartCoroutine(ShowHint());
        }
    }

    private IEnumerator ShowHint()
    {
        yield return new WaitForSeconds(0.22f);
        CheckFill();
        CheckWin();
        
    }

    private void CheckFill()
    {
        for (int i = 0; i < _level[levelIndex].Row; i++)
        {
            for (int j = 0; j < _level[levelIndex].Col; j++)
            {
                Pipe tempPipe = pipes[i, j];
                if (tempPipe.PipeType != 0)
                {
                    tempPipe.IsFilled = false;
                }
            }
        }

        Queue<Pipe> check = new Queue<Pipe>();
        HashSet<Pipe> finished = new HashSet<Pipe>();
        foreach (var pipe in startPipes)
        {
            check.Enqueue(pipe);
        }

        while (check.Count > 0)
        {
            Pipe pipe = check.Dequeue();
            finished.Add(pipe);
            List<Pipe> connected = pipe.ConnectedPipes();
            foreach (var connectedPipe in connected)
            {
                if (!finished.Contains(connectedPipe))
                {
                    check.Enqueue(connectedPipe);
                }
            }
        }

        foreach (var filled in finished)
        {
            filled.IsFilled = true;
        }

        for (int i = 0; i < _level[levelIndex].Row; i++)
        {
            for (int j = 0; j < _level[levelIndex].Col; j++)
            {
                Pipe tempPipe = pipes[i, j];
                tempPipe.UpdateFilled();
            }
        }

    }

    private void CheckWin()
    {
        for (int i = 0; i < _level[levelIndex].Row; i++)
        {
            for (int j = 0; j < _level[levelIndex].Col; j++)
            {
                if (!pipes[i, j].IsFilled && pipes[i, j].PipeType == 2)
                    return;
            }
        }

        hasGameFinished = true;
        StartCoroutine(GameFinished());
    }

    private IEnumerator GameFinished()
    {
        
        yield return new WaitForSeconds(1f);
        if(levelIndex >= _level.Length - 1) {      
            _winLevel.CallWinPopup();
            PanelGameText.instance.ShowPlayingLevel(levelIndex);
            PanelGameText.instance.ShowTimer(Timer.Instance.GetShowTimer());
            PanelGameText.instance.ShowScore();
            yield return new WaitUntil(() => Time.timeScale > 0);

            yield return new WaitForSeconds(0.3f);                 
            SceneManager.LoadSceneAsync(1);
        }
        else {
            _winLevel.CallWinPopup();
            PanelGameText.instance.ShowPlayingLevel(levelIndex);
            PanelGameText.instance.ShowTimer(Timer.Instance.GetShowTimer());
            PanelGameText.instance.ShowScore();
            yield return new WaitUntil(() => Time.timeScale > 0);

            yield return new WaitForSeconds(0.3f);
            levelIndex++;
            UnlockedNewLevel();
            DeleteLevel();
            SceneManager.LoadSceneAsync(1);
            //SpawnLevel();         
        }
    }

    private void UnlockedNewLevel(){
        
        if(!PlayerPrefs.HasKey("ReachedIndex")) PlayerPrefs.SetInt("ReachedIndex", 1);
        _index.curIndex = levelIndex ;
        //Debug.Log("Levelv " + _index.curIndex);
        if(PlayerPrefs.GetInt("ReachedIndex") > levelIndex) return;   
        //if(levelIndex > PlayerPrefs.GetInt("ReachedIndex")){
            PlayerPrefs.SetInt("ReachedIndex", levelIndex);
            PlayerPrefs.SetInt("UnlockedLevel", levelIndex);
            Debug.Log("Level " + PlayerPrefs.GetInt("UnlockedLevel") + " Unlocked");
            PlayerPrefs.Save();
        //}
    }

    public float CheckSize(){
        int _col = _level[levelIndex].Col;
        int _row = _level[levelIndex].Row;
        float _const;
        if(_col > 10){
            if(_row > _col){
                _const = 6f / _row * 1f;
            }
            else{
                _const = 10f / _col * 1f;
            }
        }
        else{
            _const = 6f / _row * 1f; 
        }
        if(_row > 5) _const -= 0.7f;
        return _const;
    }

    public void Restart(){
        //levelIndex -= 1;
        _index.curIndex = levelIndex;
    }
    
    public int GetClickedCount(){
        return clickedCount * 100 + levelIndex;
    }

    IEnumerator Delay(float t){
        yield return new WaitForSeconds(t);
    }
}
