using UnityEngine;

public class ButtonBridge : MonoBehaviour
{


   public void NextCat()
    {
        CatBehaviur.Catappears?.Invoke();
    }
    public void NextDialogueCat()
    {
        CatBehaviur.CatDialogue?.Invoke();
    }
}
