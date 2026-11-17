using UnityEngine;
using UnityEngine.InputSystem;

public class MouseDetector : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = targetCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject.CompareTag("Interable"))
            {
                Debug.Log("1");

                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    if(hit.collider.gameObject.GetComponent<DoorBehaviur>() != null)
                    {
                        DoorBehaviur door = hit.collider.gameObject.GetComponent<DoorBehaviur>();
                        door.Change();
                        Debug.Log("2");
                    }
                    
                    

                    
                       
                    
                }
            }
        }
    }
}