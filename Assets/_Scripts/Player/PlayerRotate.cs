using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRotate : MonoBehaviour
{
    private float currentYRotation = 0f;
    [SerializeField] private float tiltAngle = 40f;
    [SerializeField] private float tiltSpeed = 5f;

    private void Update()
    {
    }

    void FixedUpdate()
    {
        HandleRotateWhileMove();
    }

    private void HandleRotateWhileMove()
    {
        float targetYRotation = 0f;
        if (PlayerCtrl.instance.inputManager.InputHorizontal > 0) targetYRotation = -tiltAngle;
        else if (PlayerCtrl.instance.inputManager.InputHorizontal < 0) targetYRotation = +tiltAngle;

        currentYRotation = Mathf.Lerp(currentYRotation, targetYRotation, Time.fixedDeltaTime * tiltSpeed);

        Transform model = transform.Find("Model");

        model.rotation = Quaternion.Euler(
            transform.rotation.eulerAngles.x,
            currentYRotation,
            transform.rotation.eulerAngles.z
        );
    }
}
