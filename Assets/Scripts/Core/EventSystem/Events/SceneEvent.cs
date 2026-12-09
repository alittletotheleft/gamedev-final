using System;
using UnityEngine;

[Serializable]
public struct SceneEventOption
{
    public SceneReference sceneReference;
    public bool setActive;
}

[CreateAssetMenu(fileName = "New Scene Event", menuName = "ScriptableObjects/Events/Scene Event")]
public class SceneLoadEvent : ParamEvent<SceneEventOption> { }