using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Vector2 velocity = new(0, GameConfig.defaultSpeed);
    [SerializeField] private float speedChangeVertical = 0.8f;
    [SerializeField] private float speedChangeHorizontal = 0.8f;
    [SerializeField] private float maxSpeedVertical = 40f;
    [SerializeField] private float minSpeedVertical = -20f;
    [SerializeField] private float maxSpeedHorizontal = 20f;
    private PlayerCtrl playerCtrl;
    public Vector2 Velocity
    {
        get => velocity;
    }
    public float MaxSpeedVertical
    {
        get => maxSpeedVertical;
    }
    public float MinSpeedVertical
    {
        get => minSpeedVertical;
    }

    private void Start()
    {
        ConnectCtrl();
    }

    void ConnectCtrl()
    {
        playerCtrl = PlayerCtrl.instance;
    }

    private void Update()
    {
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        playerCtrl.playerBoundary.UpdateBounds();

        UpdateSpeed();

        playerCtrl.playerRgb.MovePosition(
            playerCtrl.playerRgb.position + velocity * Time.fixedDeltaTime
        );
    }

    private void UpdateSpeed()
    {
        velocity.y = UpdateSpeedAxis(
            velocity.y,
            speedChangeVertical,
            playerCtrl.defaultSpeed,
            playerCtrl.inputManager.InputVertical,
            true
        );
        velocity.x = UpdateSpeedAxis(
            velocity.x,
            speedChangeHorizontal,
            0,
            playerCtrl.inputManager.InputHorizontal,
            false
        );
    }


    private float UpdateSpeedAxis(float currentSpeed, float speedChange, float defaultSpeed, float InputValue, bool isVertical)
    {
        float maxSpeed = isVertical ? maxSpeedVertical : maxSpeedHorizontal;
        float minSpeed = isVertical ? minSpeedVertical : -maxSpeedHorizontal;
        if (InputValue > 0)
        {
            if (playerCtrl.playerBoundary.IsAtEdge(isVertical, true)) return defaultSpeed;
            else return Mathf.Clamp(currentSpeed + speedChange, 0, maxSpeed);
        }
        else if (InputValue < 0)
        {
            if (playerCtrl.playerBoundary.IsAtEdge(isVertical, false)) return defaultSpeed;
            else return Mathf.Clamp(currentSpeed - speedChange, minSpeed, 0);
        }
        else
        {
            return defaultSpeed;
        }
    }
}
