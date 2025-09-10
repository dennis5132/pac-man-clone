using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class nodeController : MonoBehaviour
{
    public bool canMoveLeft = false;
    public bool canMoveRight = false;
    public bool canMoveUp = false;
    public bool canMoveDown = false;

    public GameObject nodeLeft = null;
    public GameObject nodeRight = null;
    public GameObject nodeUp = null;
    public GameObject nodeDown = null;

    public bool isPelletNode = false;
    public bool hasPellet = false;

    public SpriteRenderer pelletSprite;
    public gameManager gameManager;
    public bool isPower;

    public ghostController redGhost;
    public ghostController blueGhost;
    public ghostController pinkGhost;
    public ghostController orangeGhost;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindObjectOfType<gameManager>();
        if (transform.childCount > 0)
        {
            hasPellet = true;
            isPelletNode = true;
            pelletSprite = GetComponentInChildren<SpriteRenderer>();
        }
        RaycastHit2D[] hitsDown;

        hitsDown = Physics2D.RaycastAll(transform.position, -Vector2.up);

        for (int i = 0; i < hitsDown.Length; i++)
        {
            float distance = Mathf.Abs(hitsDown[i].point.y - transform.position.y);
            if (distance < 0.4f)
            {
                canMoveDown = true;
                nodeDown = hitsDown[i].collider.gameObject;
            }
        }

        RaycastHit2D[] hitsUp;

        hitsUp = Physics2D.RaycastAll(transform.position, Vector2.up);

        for (int i = 0; i < hitsUp.Length; i++)
        {
            float distance = Mathf.Abs(hitsUp[i].point.y - transform.position.y);
            if (distance < 0.4f)
            {
                canMoveUp = true;
                nodeUp = hitsUp[i].collider.gameObject;
            }
        }

        RaycastHit2D[] hitsRight;

        hitsRight = Physics2D.RaycastAll(transform.position, Vector2.right);

        for (int i = 0; i < hitsRight.Length; i++)
        {
            float distance = Mathf.Abs(hitsRight[i].point.x - transform.position.x);
            if (distance < 0.4f && hitsRight[i].collider.tag == "cross")
            {
                canMoveRight = true;
                nodeRight = hitsRight[i].collider.gameObject;
            }
        }

        RaycastHit2D[] hitsLeft;

        hitsLeft = Physics2D.RaycastAll(transform.position, -Vector2.right);

        for (int i = 0; i < hitsLeft.Length; i++)
        {
            float distance = Mathf.Abs(hitsLeft[i].point.x - transform.position.x);
            if (distance < 0.4f && hitsLeft[i].collider.tag == "cross")
            {
                canMoveLeft = true;
                nodeLeft = hitsLeft[i].collider.gameObject;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public GameObject GetNodeFromDirection(string direction)
    {
        if (direction == "Left" && canMoveLeft)
        {
            return nodeLeft;
        }
        else if (direction == "Right" && canMoveRight)
        {
            return nodeRight;
        }
        else if (direction == "Up" && canMoveUp)
        {
            return nodeUp;
        }
        else if (direction == "Down" && canMoveDown)
        {
            return nodeDown;
        }
        else
        {
            return null;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && hasPellet)
        {
            if (isPower == true)
            {
                powerpellet(redGhost);
                powerpellet(blueGhost);
                powerpellet(pinkGhost);
                powerpellet(orangeGhost);
                gameManager.score += 40;
            }
            hasPellet = false;
            pelletSprite.enabled = false;
            gameManager.eatenPellets += 1;
            gameManager.score += 10;
            //Debug.Log(gameManager.eatenPellets);
        }
    }
    void powerpellet(ghostController thisghost)
    {
        thisghost.status = "fear";
        thisghost.stateTimer = 0;
    }
}



