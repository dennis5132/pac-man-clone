using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eyeDirection : MonoBehaviour
{
    //public ghostController movement;
    public movementScript movement;
    public ghostController controller;
    public Sprite upEyes, downEyes, rightEyes, leftEyes;
    public SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (controller.status == "fear")
        {
            spriteRenderer.sprite = null;
        }
        else
        if (movement.direction == "Up")
        {
            spriteRenderer.sprite = upEyes;
        }
        else if (movement.direction == "Down")
        {
            spriteRenderer.sprite = downEyes;
        }
        else if (movement.direction == "Left")
        {
            spriteRenderer.sprite = leftEyes;
        }
        else if (movement.direction == "Right")
        {
            spriteRenderer.sprite = rightEyes;
        }
        }
        
    }

