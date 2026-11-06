using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public float speed;// Start is called once before the first execution of Update after the MonoBehaviour is created
    public float turnSpeed;

    public InputAction MoveAction;
    public Vector2 moveInput;

    void Start()
    {
        MoveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = MoveAction.ReadValue<Vector2>();// Move the vehicle forward

        transform.Translate(Vector3.forward * Time.deltaTime * speed);

        transform.Translate(moveInput.x * Vector3.right * Time.deltaTime * turnSpeed);
    }
}
