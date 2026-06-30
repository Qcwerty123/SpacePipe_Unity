using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening; 

public class Pipe : MonoBehaviour
{

    [HideInInspector] public bool IsFilled;
    [HideInInspector] public int PipeType;
    [HideInInspector] public bool IsClicked = false;   

    [SerializeField] private Transform[] _pipePrefabs;

    public Transform currentPipe;
    private int rotation;

    private SpriteRenderer emptySprite;
    private SpriteRenderer filledSprite;
    private List<Transform> connectBoxes;

    private const int minRotation = 1;
    private const int maxRotation = 3;
    private const int rotationMultiplier = 90;

    public void Init(int pipe)
    {
        PipeType = pipe % 10;
        
        currentPipe = Instantiate(_pipePrefabs[PipeType], transform);
        //currentPipe.transform.localScale *= 1.5f;
        currentPipe.transform.localPosition = Vector3.zero;
        if (PipeType == 1 || PipeType == 2)
        {
            rotation = pipe / 10;
        }
        else
        {
            rotation = Random.Range(minRotation, maxRotation + 1);
        }
        currentPipe.transform.eulerAngles = new Vector3(0, 0, rotation * rotationMultiplier);

        if (PipeType == 0 || PipeType == 1)
        {
            IsFilled = true;
        }

        if (PipeType == 0)
        {
            return;
        }

        emptySprite = currentPipe.GetChild(0).GetComponent<SpriteRenderer>();
        emptySprite.gameObject.SetActive(!IsFilled);
        filledSprite = currentPipe.GetChild(1).GetComponent<SpriteRenderer>();
        filledSprite.gameObject.SetActive(IsFilled);

        connectBoxes = new List<Transform>();
        for (int i = 2; i < currentPipe.childCount; i++)
        {
            connectBoxes.Add(currentPipe.GetChild(i));
        }
    }

    public void UpdateInput()
    {
        if (Time.timeScale == 0) return;
        if (PipeType == 0 || PipeType == 1 || PipeType == 2)
        {
            return;
        }

        rotation = (rotation + 1) % (maxRotation + 1);
        //
        currentPipe.transform.DOLocalRotate(new Vector3(0, 0, rotation * rotationMultiplier), 0.2f);
        //currentPipe.transform.eulerAngles = new Vector3(0, 0, rotation * rotationMultiplier);
    }

    public void UpdateFilled()
    {
        if (PipeType == 0) return;
        emptySprite.gameObject.SetActive(!IsFilled);
        filledSprite.gameObject.SetActive(IsFilled);
    }

    public List<Pipe> ConnectedPipes()
    {
        List<Pipe> result = new List<Pipe>();

        foreach (var box in connectBoxes)
        {
            RaycastHit2D[] hit = Physics2D.RaycastAll(box.transform.position, Vector2.zero, 0.1f);
            for (int i = 0; i < hit.Length; i++)
            {
                result.Add(hit[i].collider.transform.parent.parent.GetComponent<Pipe>());
            }
        }

        return result;
    }
    public void DeleteOldCell(){
        Destroy(gameObject);
    }
}
