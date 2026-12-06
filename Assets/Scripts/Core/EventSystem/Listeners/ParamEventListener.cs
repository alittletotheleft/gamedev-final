using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class ParamEventListener<T> : MonoBehaviour
{   
    [SerializeField] private ParamEvent<T> _event;
    [SerializeField] private UnityEvent<T> _response;

    private void OnEnable()
    {
        _event.Subscribe(this);
    }

    private void OnDisable()
    {
        _event.Unsubscribe(this);
    }

    public void OnEventInvoked(T param)
    {
        _response.Invoke(param);
    }
}