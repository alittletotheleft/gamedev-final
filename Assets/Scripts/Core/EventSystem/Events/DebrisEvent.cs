using System;
using UnityEngine;

[Serializable]
public struct DebrisEventOption
{
    public int value;
    public int score;
}

[CreateAssetMenu(fileName = "New Debris Event", menuName = "ScriptableObjects/Events/Debris Event")]
public class DebrisEvent : ParamEvent<DebrisEventOption> { }