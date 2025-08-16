using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerCtrl : MonoBehaviour
{
    static public PlayerCtrl instance;
    [SerializeField] public PlayerStatus playerStatus;
    [SerializeField] public Rigidbody2D playerRgb;
    [SerializeField] public PlayerBoundary playerBoundary;
    [SerializeField] public PlayerMovement playerMovement;
    public InputManager inputManager;
    public UIManager uiManager;
    public float defaultSpeed = GameConfig.defaultSpeed;

    void Awake()
    {
        Singleton();
    }

    void Start()
    {
        ConnectToComponents();
    }

    void Singleton()
    {
        instance = this;
    }

    void ConnectToComponents()
    {
        if (playerStatus == null)
        {
            playerStatus = GetComponent<PlayerStatus>();
        }
        if (playerRgb == null)
        {
            playerRgb = GetComponent<Rigidbody2D>();
        }
        if (playerBoundary == null)
        {
            playerBoundary = GetComponent<PlayerBoundary>();
        }
        if (playerMovement == null)
        {
            playerMovement = GetComponent<PlayerMovement>();
        }
        if (inputManager == null)
        {
            inputManager = InputManager.Instance;
        }
        if (uiManager == null)
        {
            uiManager = UIManager.instance;
        }
    }

    private void Update()
    {
        
    }
}
