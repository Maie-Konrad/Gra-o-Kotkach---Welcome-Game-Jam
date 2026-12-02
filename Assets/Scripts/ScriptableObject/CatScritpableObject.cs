using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CatScritpableObject", menuName = "Scriptable Objects/CatScritpableObject")]
public class CatScritpableObject : ScriptableObject
{
   public string Name;
  
    public string[] Dialogs;

    public GameObject catobeject;



    public string CatName()
    {
        return Name;
    }


}
