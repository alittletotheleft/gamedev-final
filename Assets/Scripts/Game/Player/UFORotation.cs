using System;
using UnityEngine;

public class UFORotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 10f;
    
    private void Update()
    {
        transform.Rotate(new Vector3(0, rotationSpeed, 0) * Time.deltaTime);
    }
}
