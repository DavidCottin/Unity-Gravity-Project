using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EDoorType : byte
{
    Unknown,
    Exit,
    Entrance
}

public class Door : MonoBehaviour
{
    public Door counterpart;
    public EDoorType type;

    public bool DoorAction()
    {
        if (type == EDoorType.Exit)
        {
            Game.Instance.NextRoom(counterpart);
            return true;
        }
        else
        {
            return false;
        }
    }
}
