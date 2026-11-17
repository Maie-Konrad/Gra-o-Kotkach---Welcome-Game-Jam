using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public static Action<Rooms> ChangeRoom;

    [SerializeField] List<GameObject> _rooms = new List<GameObject>();
    public enum Rooms
    {
        MainRoom, KitkuRoom
    }
    private void Update()
    {

    }
    public void _ChangeRooms(Rooms rooms)
    {
        SceneManager.LoadScene(((int)rooms));
    }
    private void OnEnable()
    {
        ChangeRoom += _ChangeRooms;
    }

    private void OnDisable()
    {
        ChangeRoom -= _ChangeRooms;
    }

}
