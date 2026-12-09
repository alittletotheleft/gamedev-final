using System;
using UnityEngine;

[Serializable]
public struct HealthBarEventOption
{
    public Transform obj;
    public int value;
    public int maxValue;
}

[CreateAssetMenu(fileName = "New Health Bar Event", menuName = "ScriptableObjects/Events/Health Bar Event")]
public class HealthBarEvent : ParamEvent<HealthBarEventOption> { }