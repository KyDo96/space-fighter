using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    private static InputManager instance;
    public static InputManager Instance
    {
        get => instance;
    }
    [SerializeField] private float inputHorizontal = 0f;
    [SerializeField] private float inputVertical = 0f;
    public float InputHorizontal { get { return inputHorizontal; } }
    public float InputVertical { get { return inputVertical; } }

    void Awake ()
    {
        instance = this;
    }

    void Update()
    {
        GetIuputDirection();
    }

    void GetIuputDirection()
    {
        inputHorizontal = Input.GetAxis("Horizontal");
        inputVertical = Input.GetAxis("Vertical");
    }
}
