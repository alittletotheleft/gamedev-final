using UnityEngine;
using UnityEngine.Events;

public class VoidEventListener : MonoBehaviour
{   
    [SerializeField] private VoidEvent _event;
    [SerializeField] private UnityEvent _response;

    private void OnEnable()
    {
        _event.Subscribe(this);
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