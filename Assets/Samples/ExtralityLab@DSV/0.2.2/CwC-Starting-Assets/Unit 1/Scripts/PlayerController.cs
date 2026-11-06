using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Movement tuning (editable in Inspector)
    public float speed= 5.0f;
    public float turnSpeed = 100f;
    //Input System action exposed in Inspector for binding(WASD/Arrow keys)

    public InputAction MoveAction;
    //Current input value(x=left/right,y=forward/backward),kept private for internal use
    private Vector2 moveInput;
   // public Vector2 moveInput;

    void Start()
    {//Enable the MoveAction so it starts reading input
        MoveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        //Read forward/back along local Z using the y component
        moveInput = MoveAction.ReadValue<Vector2>();// Move the vehicle forward

        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);
        //Rotate around local y(yaw)using the x component
        transform.Rotate(Vector3.up,Time.deltaTime * turnSpeed*moveInput.x);

       // transform.Translate(moveInput.x * Vector3.right * Time.deltaTime * turnSpeed);
    }
}
