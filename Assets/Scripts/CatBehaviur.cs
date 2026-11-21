using System;
using TMPro;
using UnityEngine;

public class CatBehaviur : MonoBehaviour
{
    public GameObject catobject;
    public Transform transformCat;
    public TextMeshProUGUI NameCat;
    public TextMeshProUGUI DialogCat;


    public static Action CatDialogue;
    public static Action Catappears;
    private int CurrentDialogue = 0;
    private int CurrentCatIndex = 0;
    //private void Start()
    //{
    //    DialogCat.text = GameManager.Instance.CurrentCats[CurrentCatIndex].Dialogs[CurrentDialogue];
    //    CurrentDialogue++;


    //}
    private void OnEnable()
    {
        CatDialogue += NextDialog;
        Catappears += EnterCatnNewCat;

    }
    private void OnDisable()
    {
        CatDialogue -= NextDialog;
        Catappears -= EnterCatnNewCat;

    }
   

    private void EnterCatnNewCat()
    {
        ExitCat();

        catobject = GameManager.Instance.CurrentCats[CurrentCatIndex].catobeject;
        NameCat.text = GameManager.Instance.CurrentCats[CurrentCatIndex].Name;

        CurrentCatIndex++;
    }
    private void NextDialog()
    {
        DialogCat.text = GameManager.Instance.CurrentCats[CurrentCatIndex].Dialogs[CurrentDialogue];
        CurrentDialogue++;
    }
    private void ExitCat()
    {

    }



}
