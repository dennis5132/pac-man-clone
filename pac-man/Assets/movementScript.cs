using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class movementScript : MonoBehaviour
{
    public GameObject currentNode;
    public float speed = 4f;

    public string direction = "";
    public string lastMovingDirection = "";

    public nodeController startNodeController;
    public nodeController currentNodeController;

    public GameObject leftHall;
    public GameObject rightHall;

    private bool running;

    // Start is called before the first frame update
    void Start()
    {
        //startUp();
        running = true;
        currentNode = startNodeController.gameObject;
        transform.position = startNodeController.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        currentNodeController = currentNode.GetComponent<nodeController>();
        if (running)
        {
            transform.position = Vector2.MoveTowards(transform.position, currentNode.transform.position, speed * Time.deltaTime);
        }
        

        if (transform.position == currentNode.transform.position)
        {
            
            GameObject newNode = currentNodeController.GetNodeFromDirection(direction);

            if (newNode != null)
            {
                currentNode = newNode;
                lastMovingDirection = direction;
            }
            else
            {
                direction = lastMovingDirection;
                newNode = currentNodeController.GetNodeFromDirection(direction);
                if (newNode != null)
                {
                    currentNode = newNode;
                }
            }
            if (currentNode == leftHall && direction == "Left")
            {

                transform.position = rightHall.transform.position;
                currentNode = rightHall;
            }
            if (currentNode == rightHall && direction == "Right")
            {

                transform.position = leftHall.transform.position;
                currentNode = leftHall;
            }
        }
        
    }
    public void SetDirection(string newDirection)
    {
        direction = newDirection;
    }
    public void startUp()
    {
        running = false;
        float animationTime = 0;
        while (animationTime < 90)
        {
            animationTime += Time.deltaTime;
        }
        if (animationTime >= 90)
        {
            currentNode = startNodeController.gameObject;
            transform.position = startNodeController.transform.position;
            running = true;
        }
        
    }
    
}
