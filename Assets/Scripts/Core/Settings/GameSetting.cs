using UnityEngine;

public abstract class GameSetting<T> : ScriptableObject
{
    [SerializeField] protected string key;
    public string Key { get => key; }
    protected T value;
    public T Value { get => OnValueGet(); set { OnValueSet(value); } }
    [SerializeField] protected T defaultValue;
    public T DefaultValue { get => defaultValue; }
    protected bool isLoaded = false;

    public abstract void Initialize();
    protected abstract T OnValueGet();
    protected abstract void OnValueSet(T value);
}