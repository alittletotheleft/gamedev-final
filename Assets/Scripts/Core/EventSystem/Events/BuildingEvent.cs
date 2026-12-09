using System;
using UnityEngine;

[Serializable]
public struct BuildingEventOption
{
    public int score;
}

[CreateAssetMenu(fileName = "New Building Event", menuName = "ScriptableObjects/Events/Building Event")]
public class BuildingEvent : ParamEvent<BuildingEventOption> { }