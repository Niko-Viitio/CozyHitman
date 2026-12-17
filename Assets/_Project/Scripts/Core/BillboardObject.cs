// Script to synchronize object's rotation with the camera to make it always face the camera.

using System;
using UnityEngine;

public class BillboardObject : MonoBehaviour
{
    [SerializeField] private Vector3 rotationOffset;

    private void Start()
    {
        UpdateRotation();
    }

    private void Update()
    {
        UpdateRotation();
    }

    private void UpdateRotation()
    {
        transform.LookAt(transform.position - Camera.main.transform.forward);
        transform.Rotate(rotationOffset);
    }
}
