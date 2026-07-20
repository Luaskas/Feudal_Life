using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Player_Controller : MonoBehaviour
{
    public Rigidbody rb;
    public float moveSpeed = 5f;
    //[FormerlySerializedAs("playerControls")] public InputAction playerMovement;
    public PlayerInputActions PlayerControls;
    
    Vector2 moveDirection =  Vector2.zero;
    private InputAction move;
    
    private void Awake()
    {
        PlayerControls = new PlayerInputActions();
    }

    private void OnEnable()
    {
        //playerMovement.Enable();
        move = PlayerControls.Player.Move;
        move.Enable();
    }

    private void OnDisable()
    {
        //playerMovement.Disable();
        move.Disable();
    }

    private void FixedUpdate()
    {
        moveDirection = move.ReadValue<Vector2>();
        rb.linearVelocity = moveDirection * moveSpeed;
        
    }
    
}
