using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class ShakeComponent : MonoBehaviour
{
    [SerializeField] private float shakeIntensity = 1f;
    [SerializeField] private AnimationCurve shakeIntensityCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
    [SerializeField] private float shakeDuration = 0.35f;
    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        originalPosition = transform.position;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    public void Shake()
    {
        if (GameManager.IsPaused) return;
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
            transform.position = originalPosition;
        }
        shakeCoroutine = StartCoroutine(ShakeCoroutine());
    }

    private IEnumerator ShakeCoroutine()
    {
        float time = 0f;
        originalPosition = transform.position;
        while (time < shakeDuration)
        {
            float actualIntensity = Mathf.Lerp(
                0f,
                shakeIntensity,
                shakeIntensityCurve.Evaluate(time / shakeDuration)
            );
            Vector3 shakePosition = new(
                Random.Range(originalPosition.x - actualIntensity, originalPosition.x + actualIntensity),
                Random.Range(originalPosition.y - actualIntensity, originalPosition.y + actualIntensity),
                Random.Range(originalPosition.z - actualIntensity, originalPosition.z + actualIntensity)
            );
            transform.position = shakePosition;
            time += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPosition;
    }
}
