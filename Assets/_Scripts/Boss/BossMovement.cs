using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMovement : MonoBehaviour
{
    [SerializeField] float rotatePeriod = 15f;
    [SerializeField] float rotateAngleRange = 45f;
    Vector3 leftTarget;
    Vector3 bottomTarget;
    Vector3 rightTarget;
    Vector3 topTarget;
    Vector3? currentTarget = null;

    private void Awake()
    {
        GetTargetsPosition();
    }

    void GetTargetsPosition()
    {
        topTarget = transform.position;
        leftTarget = new Vector3(-50, transform.position.y - 20, 0);
        bottomTarget = new Vector3(0, transform.position.y - 40, 0);
        rightTarget = new Vector3(50, transform.position.y - 20, 0);
        currentTarget = leftTarget;
    }

    void Update()
    {
        AutoRotate();
    }

    void AutoRotate()
    {
        float angle = rotateAngleRange * Mathf.Sin((2 * Mathf.PI / rotatePeriod) * Time.time);

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void FixedUpdate()
    {
        ChangeCurrentTarget();
        Move();
    }

    void ChangeCurrentTarget()
    {
        if (currentTarget != null && Vector3.Distance(transform.position, currentTarget.Value) < 0.1f)
        {
            if (currentTarget == leftTarget)
            {
                currentTarget = bottomTarget;
            }
            else if (currentTarget == bottomTarget)
            {
                currentTarget = rightTarget;
            }
            else if (currentTarget == rightTarget)
            {
                currentTarget = topTarget;
            }
            else
            {
                currentTarget = null;
            }
        }
        
    }

    void Move()
    {
        if (currentTarget == null) return;
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.Value, 0.1f);
    }
}
