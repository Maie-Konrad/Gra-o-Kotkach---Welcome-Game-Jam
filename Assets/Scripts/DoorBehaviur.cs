using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorBehaviur : MonoBehaviour
{

    [SerializeField]ChangeScene.Rooms Room;

    public void Change()
    {
        ChangeScene.ChangeRoom(Room);
    }

}
