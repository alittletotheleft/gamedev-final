// using System;
using UnityEngine;
using UnityEngine.Events;

// IDK IDK IDK IDK IDK IDK
// [Serializable]
// public struct EventResponse<T>
// {
//     public T _event;
//     public UnityEvent _response;
// }

public class VoidEventListener : MonoBehaviour
{   
    [SerializeField] private VoidEvent _event;
    [SerializeField] private UnityEvent _response;
    // [SerializeField] private EventResponse<VoidEvent>[] eventResponses;

    private void OnEnable()
    {
        _event.Subscribe(this);
        // foreach (EventResponse<VoidEvent> er in eventResponses)
        // {
        //     er._event.Subscribe(this);
        // }
    }

    private void OnDisable()
    {
        _event.Unsubscribe(this);
    }

    public void OnEventInvoked()
    {
        _response.Invoke();
    }
}