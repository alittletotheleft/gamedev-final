using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[RequireComponent(typeof(Button))]
public class ExitButton : MonoBehaviour
{
    // private Button button;
    // [SerializeField] private TMP_Text buttonText;
    // [SerializeField] private float timeout = 3f;
    // [SerializeField] private UnityEvent response;
    // private string originalText;
    // private Coroutine timeoutCoroutine;

    // private void Awake()
    // {
    //     button = GetComponent<Button>();
    //     timeoutCoroutine = null;
    // }

    // private void Start()
    // {
    //     originalText = buttonText.text;
    // }

    // public void OnClick()
    // {
    //     if (timeoutCoroutine == null)
    //     {
    //         timeoutCoroutine = StartCoroutine(Timeout());
    //     }
    //     else
    //     {
    //         StopAllCoroutines();    
    //         response.Invoke();
    //     }
    // }

    // private IEnumerator Timeout()
    // {
    //     float time = timeout;
    //     float previousTime = time;
    //     buttonText.SetText($"confirm ({Mathf.CeilToInt(time)})");
    //     while (time > 0f)
    //     {
    //         if (Mathf.CeilToInt(time) != Mathf.CeilToInt(previousTime))
    //         {
    //             buttonText.SetText($"confirm ({Mathf.CeilToInt(time)})");
    //             previousTime = time;
    //         }
    //         time -= Time.deltaTime;
    //         yield return null;
    //     }
    //     buttonText.SetText(originalText);
    //     timeoutCoroutine = null;
    // }
}