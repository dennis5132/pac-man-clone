using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class controlScript : MonoBehaviour
{
    public InputAction playerControls;
    //InputAction moveAction;
    public Vector2 moveDirection;

    movementScript movementController;
    public Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        movementController = GetComponent<movementScript>();
        //moveAction = InputSystem.actions.FindAction("Move");
        ResetAnim("moveLeft");
        animator.SetBool("defeat", false);
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = playerControls.ReadValue<Vector2>();
        if (moveDirection.y > 0)
        {
            movementController.SetDirection("Up");
            ResetAnim("moveUp");
        }
        if (moveDirection.y < 0)
        {
            movementController.SetDirection("Down");
            ResetAnim("moveDown");
        }
        if (moveDirection.x > 0)
        {
            movementController.SetDirection("Right");
            ResetAnim("moveRight");
        }
        if (moveDirection.x < 0)
        {
            movementController.SetDirection("Left");
            ResetAnim("moveLeft");
        }
    }
    private void OnEnable()
    {
        playerControls.Enable();
    }
    private void OnDisable()
    {
        playerControls.Disable();
    }
    public void ResetAnim(string anim)
    {
        if (anim != "moveLeft") 
        { 
            animator.SetBool("moveLeft", false);
        }
        if (anim != "moveLeft")
        {
            animator.SetBool("moveRight", false); 
        }
        if (anim != "moveUp")
        {
            animator.SetBool("moveUp", false); 
        }
        if (anim != "moveDown")
        {
            animator.SetBool("moveDown", false);
        }

        animator.SetBool(anim, true);
    }
}

