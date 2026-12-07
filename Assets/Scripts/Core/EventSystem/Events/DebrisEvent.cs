using System;
using UnityEngine;

[Serializable]
public struct DebrisEventOption
{
    public int value;
}

[CreateAssetMenu(fileName = "New Debris Event", menuName = "ScriptableObjects/Events/Debris Event")]
public class DebrisEvent : ParamEvent<DebrisEventOption> { }