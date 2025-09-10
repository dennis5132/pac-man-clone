using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class ghostController : MonoBehaviour
{
    public movementScript movement;
    public gameManager gameManager;

    public Vector2 moveDirection;
    public Vector2 movegoal = new Vector2(-4, -4.5f);
    private Vector2 baseGoal;
    private Vector2 cornerGoal;

    public GameObject[] falseNodes;
    public GameObject pacman;
    public GameObject inky;

    public string newdirection;
    public string whatGhost; // Naam van de geest (inky, pinky, etc.)
    public string status;    // Huidige status: chase, scatter, fear, eaten, box

    public float stateTimer;
    public float boxLength;
    private bool touchOther;

    public Sprite basesprite, scaredsprite;
    public SpriteRenderer baserenderer;
    public Color basecolor;
    public Animator animator;

    private movementScript pacmanMovement;

    void Start()
    {
        status = "box";

        // Pas snelheid en boxLength aan op basis van het level
        movement.speed *= Mathf.Pow(1.03f, gameManager.level);
        boxLength *= Mathf.Pow(0.83f, gameManager.level);

        basecolor = baserenderer.color;
        pacmanMovement = pacman.GetComponent<movementScript>();
    }

    void Update()
    {
        stateTimer += Time.deltaTime; // Houd tijd bij in huidige status

        UpdateStatus();               // Wissel status indien nodig (chase/scatter/etc.)
        UpdateGoals();                // Bepaal het doel op basis van type geest
        UpdateAppearanceAndDirection(); // Pas sprite aan en kies richting

        movement.SetDirection(newdirection); // Geef richting door aan movement script
    }

    // Wisselt tussen chase, scatter of box afhankelijk van de tijd
    private void UpdateStatus()
    {
        if ((status == "chase" && stateTimer >= gameManager.chaseLength) ||
            (status == "scatter" && stateTimer >= gameManager.scatterLength))
        {
            status = status == "chase" ? "scatter" : "chase";
            stateTimer = 0;
        }
        else if (status == "box" && stateTimer >= boxLength)
        {
            status = "chase";
        }
    }

    // Bepaalt het doel (baseGoal en cornerGoal) per type geest
    private void UpdateGoals()
    {
        switch (whatGhost)
        {
            case "inky":
                baseGoal = pacman.transform.position;
                cornerGoal = new Vector2(4, 4.5f);
                break;

            case "pinky":
                cornerGoal = new Vector2(4, -4.5f);
                baseGoal = GetOffsetPacmanPosition(pacmanMovement.direction);
                break;

            case "blinky":
                cornerGoal = new Vector2(-4, 4.5f);
                Vector2 midPos = GetOffsetPacmanPosition(pacmanMovement.direction);
                Vector2 diff = midPos - (Vector2)inky.transform.position;
                baseGoal = midPos + diff;
                break;

            case "clyde":
                cornerGoal = new Vector2(-4, -4.5f);
                baseGoal = Vector2.Distance(transform.position, pacman.transform.position) > 3
                    ? pacman.transform.position
                    : cornerGoal;
                break;

            default:
                Debug.LogError("No ghost type detected!");
                break;
        }
    }

    // Verwerkt uiterlijk, animaties en richtingskeuze op basis van status
    private void UpdateAppearanceAndDirection()
    {
        if (status == "chase" || status == "scatter" || status == "box")
        {
            UpdateChaseScatterBoxState(); // Normale gedrag/status
        }
        else if (status == "eaten")
        {
            // Spook gaat terug naar spawn
            movegoal = new Vector2(0f, 1.26f);
            animator.enabled = false;
            baserenderer.sprite = null;
        }

        // Alleen 'eaten' schakelt animator uit
        if (status != "eaten")
            animator.enabled = true;

        if (status == "fear")
        {
            HandleFearState(); // Willekeurige beweging en angst animaties
        }
        else
        {
            HandleNormalMovement(); // Normale AI-richtingsbepaling
        }
    }

    // Stel het doel in en verander sprite voor chase/scatter/box
    private void UpdateChaseScatterBoxState()
    {
        baserenderer.sprite = basesprite;

        switch (status)
        {
            case "chase":
                movegoal = baseGoal;
                break;
            case "scatter":
                movegoal = cornerGoal;
                break;
            case "box":
                movegoal = new Vector2(0f, 0.33f);
                break;
        }
    }

    // Wanneer het spook bang is (na power-pellet)
    private void HandleFearState()
    {
        animator.SetBool("base", false);

        // Begin knipperende animatie wanneer bijna over
        if (stateTimer >= gameManager.fearLength * 0.7f)
        {
            animator.SetBool("scared", false);
            animator.SetBool("blinking", true);
        }
        else
        {
            animator.SetBool("scared", true);
            animator.SetBool("blinking", false);
        }

        baserenderer.sprite = scaredsprite;
        baserenderer.color = Color.white;

        // Angst voorbij, terug naar chase
        if (stateTimer >= gameManager.fearLength)
        {
            status = "chase";
            stateTimer = 0;
            gameManager.eatenGhosts = 0;
        }

        // Kies een willekeurige toegestane richting
        List<string> posDirections = GetPossibleDirections();
        newdirection = posDirections[Random.Range(0, posDirections.Count)];
    }

    // AI bepaalt de richting die het dichtst bij het doel ligt
    private void HandleNormalMovement()
    {
        animator.SetBool("base", true);
        animator.SetBool("scared", false);
        animator.SetBool("blinking", false);
        baserenderer.color = basecolor;

        float shortestDistance = float.MaxValue;

        foreach (var dir in GetDirectionOptions())
        {
            Vector2 targetPos = dir.node.transform.position;
            float dist = Vector2.Distance(targetPos, movegoal);
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                newdirection = dir.name;
            }
        }
    }

    // Geeft aangepaste Pacman-positie op basis van bewegingsrichting
    private Vector2 GetOffsetPacmanPosition(string direction)
    {
        Vector2 offset = direction switch
        {
            "Up" => Vector2.up * 1.28f,
            "Down" => Vector2.down * 1.28f,
            "Left" => Vector2.left * 1.28f,
            "Right" => Vector2.right * 1.28f,
            _ => Vector2.zero
        };
        return (Vector2)pacman.transform.position + offset;
    }

    // Haal mogelijke richtingen op afhankelijk van knooppunt en blokkades
    private List<(string name, GameObject node)> GetDirectionOptions()
    {
        var directions = new List<(string, GameObject)>();
        var node = movement.currentNodeController;

        if (node.canMoveUp && movement.lastMovingDirection != "Down")
            directions.Add(("Up", node.nodeUp));
        if (node.canMoveDown && movement.lastMovingDirection != "Up")
            directions.Add(("Down", node.nodeDown));
        if (node.canMoveRight && movement.lastMovingDirection != "Left" && !falseNodes.Contains(node.nodeRight))
            directions.Add(("Right", node.nodeRight));
        if (node.canMoveLeft && movement.lastMovingDirection != "Right" && !falseNodes.Contains(node.nodeLeft))
            directions.Add(("Left", node.nodeLeft));

        return directions;
    }

    // Extract alleen richtingnamen uit direction options
    private List<string> GetPossibleDirections()
    {
        return GetDirectionOptions().Select(d => d.name).ToList();
    }

    // Collision met Pac-Man of respawnzone
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (status != "fear" && status != "eaten")
                gameManager.lifeloss(); // Pac-Man wordt geraakt
            else
            {
                status = "eaten";       // Spook wordt opgegeten
                gameManager.ghostEat();
            }
        }
        else if (collision.CompareTag("Respawn") && status == "eaten")
        {
            status = "chase";           // Spook komt terug tot leven
            gameManager.eatenGhosts--;
        }
    }

    // Detectie voor andere spoken aanraken
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("ghost"))
            touchOther = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("ghost"))
            touchOther = false;
    }
}

//{
//    public movementScript movement;
//    public gameManager gameManager;

//    public Vector2 moveDirection;
//    public Vector2 movegoal = new Vector2(-4, -4.5f);
//    private Vector2 baseGoal;
//    private Vector2 cornerGoal;

//    public GameObject[] falseNodes;
//    public GameObject pacman;
//    public GameObject inky;

//    public string newdirection;
//    public string whatGhost;
//    public string status;

//    public float stateTimer;
//    public float boxLength;
//    private bool touchOther;

//    public Sprite basesprite, scaredsprite;
//    public SpriteRenderer baserenderer;
//    public Color basecolor;
//    public Animator animator;



//    // Start is called before the first frame update
//    void Start()
//    {
//        status = "box";
//        movement.speed *= Mathf.Pow(1.03f, gameManager.level);
//        boxLength *= Mathf.Pow(0.83f, gameManager.level);
//        basecolor = baserenderer.color;
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        stateTimer += Time.deltaTime;

//        if (status == "chase" && stateTimer >= gameManager.chaseLength)
//        {
//            status = "scatter";
//            stateTimer = 0;
//        }
//        if (status == "scatter" && stateTimer >= gameManager.scatterLength)
//        {
//            status = "chase";
//            stateTimer = 0;
//        }
//        if (status == "box" && stateTimer >= boxLength)
//        {
//            status = "chase";
//        }

//        if (whatGhost == "inky")
//        {
//            baseGoal = pacman.transform.position;
//            cornerGoal = new Vector2(4, 4.5f);
//        }
//        else if (whatGhost == "pinky")
//        {
//            cornerGoal = new Vector2(4, -4.5f);
//            if (pacman.GetComponent<movementScript>().direction == "Up")
//            {
//                baseGoal = new Vector2(pacman.transform.position.x, pacman.transform.position.y + 1.28f);
//            }
//            else if (pacman.GetComponent<movementScript>().direction == "Down")
//            {
//                baseGoal = new Vector2(pacman.transform.position.x, pacman.transform.position.y - 1.28f);
//            }
//            else if (pacman.GetComponent<movementScript>().direction == "Left")
//            {
//                baseGoal = new Vector2(pacman.transform.position.x + 1.28f, pacman.transform.position.y);
//            }
//            else if (pacman.GetComponent<movementScript>().direction == "Right")
//            {
//                baseGoal = new Vector2(pacman.transform.position.x - 1.28f, pacman.transform.position.y);
//            }
//        }
//        else if (whatGhost == "blinky")
//        {
//            cornerGoal = new Vector2(-4, 4.5f);
//            Vector2 midPos = transform.position;
//            if (pacman.GetComponent<movementScript>().direction == "Up")
//            {
//                midPos = new Vector2(pacman.transform.position.x, pacman.transform.position.y + 1.28f);
//            }
//            else if (pacman.GetComponent<movementScript>().direction == "Down")
//            {
//                midPos = new Vector2(pacman.transform.position.x, pacman.transform.position.y - 1.28f);
//            }
//            else if (pacman.GetComponent<movementScript>().direction == "Left")
//            {
//                midPos = new Vector2(pacman.transform.position.x + 1.28f, pacman.transform.position.y);
//            }
//            else if (pacman.GetComponent<movementScript>().direction == "Right")
//            {
//                midPos = new Vector2(pacman.transform.position.x - 1.28f, pacman.transform.position.y);
//            }

//            float xdis = midPos.x - inky.transform.position.x;
//            float ydis = midPos.y - inky.transform.position.y;
//            baseGoal = new Vector2(xdis + midPos.x, ydis + midPos.y);
//        }
//        else if (whatGhost == "clyde")
//        {
//            cornerGoal = new Vector2(-4, -4.5f);
//            if (Vector2.Distance(transform.position, pacman.transform.position) > 3)
//            {
//                baseGoal = pacman.transform.position;
//            }
//            else
//            {
//                baseGoal = cornerGoal;
//            }
//        }
//        else
//        {
//            Debug.LogError("no ghost detected");
//        }

//        if (status == "chase")
//        {
//            movegoal = baseGoal;
//            baserenderer.sprite = basesprite;
//        }
//        else if (status == "scatter")
//        {
//            movegoal = cornerGoal;
//            baserenderer.sprite = basesprite;
//        }
//        else if (status == "box")
//        {
//            baserenderer.sprite = basesprite;
//            movegoal = new Vector2(0f, 0.33f);
//        }
//        else if (status == "eaten")
//        {
//            movegoal = new Vector2(0f, 1.26f);
//            animator.enabled = false;
//            baserenderer.sprite = null;
//        }
//        if (status != "eaten")
//        {
//            animator.enabled = true;
//        }



//        float shortestDistance = 1000000;
//        if (status != "fear")
//        {
//            baserenderer.color = basecolor;
//            //if(status == "eaten")
//            //{
//            //    animator.SetBool("eaten", true);
//            //    animator.SetBool("base", false);
//            //}
//            //else
//            //{
//                animator.SetBool("base", true);
//            //    animator.SetBool("eaten", false);

//            //}

//            animator.SetBool("scared", false);
//            animator.SetBool("blinking", false);

//            if (movement.currentNodeController.canMoveUp == true && movement.lastMovingDirection != "Down")
//            {
//                if (Vector2.Distance(movement.currentNodeController.nodeUp.transform.position, movegoal) < shortestDistance)
//                {
//                    shortestDistance = Vector2.Distance(movement.currentNodeController.nodeUp.transform.position, movegoal);
//                    newdirection = "Up";
//                }
//            }
//            if (movement.currentNodeController.canMoveDown == true && movement.lastMovingDirection != "Up")
//            {
//                if (Vector2.Distance(movement.currentNodeController.nodeDown.transform.position, movegoal) < shortestDistance)
//                {
//                    shortestDistance = Vector2.Distance(movement.currentNodeController.nodeDown.transform.position, movegoal);
//                    newdirection = "Down";
//                }
//            }
//            if (movement.currentNodeController.canMoveRight == true && movement.lastMovingDirection != "Left" && falseNodes.Contains(movement.currentNodeController.nodeRight) == false)
//            {
//                if (Vector2.Distance(movement.currentNodeController.nodeRight.transform.position, movegoal) < shortestDistance)
//                {
//                    shortestDistance = Vector2.Distance(movement.currentNodeController.nodeRight.transform.position, movegoal);
//                    newdirection = "Right";
//                }
//            }
//            if (movement.currentNodeController.canMoveLeft == true && movement.lastMovingDirection != "Right" && falseNodes.Contains(movement.currentNodeController.nodeLeft) == false)
//            {
//                if (Vector2.Distance(movement.currentNodeController.nodeLeft.transform.position, movegoal) < shortestDistance)
//                {
//                    shortestDistance = Vector2.Distance(movement.currentNodeController.nodeLeft.transform.position, movegoal);
//                    newdirection = "Left";
//                }
//            }
//        }
//        else
//        {
//            animator.SetBool("base", false);
//            if (stateTimer >= gameManager.fearLength * 0.7)
//            {
//                animator.SetBool("scared", false);
//                animator.SetBool("blinking", true);
//            }
//            else
//            {
//                animator.SetBool("scared", true);
//                animator.SetBool("blinking", false);
//            }

//            baserenderer.sprite = scaredsprite;
//            baserenderer.color = new Color(1f, 1f, 1f, 1f);
//            if (stateTimer >= gameManager.fearLength)
//            {
//                status = "chase";
//                stateTimer = 0;
//                gameManager.eatenGhosts = 0;
//            }
//            List<string> posDirections = new List<string>();

//            if (movement.currentNodeController.canMoveUp == true && movement.lastMovingDirection != "Down")
//            {
//                posDirections.Add("Up");
//            }
//            if (movement.currentNodeController.canMoveDown == true && movement.lastMovingDirection != "Up")
//            {
//                posDirections.Add("Down");
//            }

//            if (movement.currentNodeController.canMoveRight == true && movement.lastMovingDirection != "Left" && falseNodes.Contains(movement.currentNodeController.nodeRight) == false)
//            {
//                posDirections.Add("Right");
//            }
//            if (movement.currentNodeController.canMoveLeft == true && movement.lastMovingDirection != "Right" && falseNodes.Contains(movement.currentNodeController.nodeLeft) == false)
//            {
//                posDirections.Add("Left");
//            }
//            newdirection = posDirections[Random.Range(0, posDirections.Count)];

//        }
//        movement.SetDirection(newdirection);


//    }
//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if (collision.CompareTag("Player"))
//        {
//            if (status != "fear" && status != "eaten")
//            {
//                gameManager.lifeloss();
//            }
//            else 
//            {
//                status = "eaten";
//                gameManager.ghostEat();
//            }

//        } 
//        if (collision.CompareTag("Respawn") && status == "eaten")
//        {
//            status = "chase";
//            gameManager.eatenGhosts--;
//        }
//    }
//    private void OnTriggerStay2D(Collider2D collision)
//    {
//        if (collision.CompareTag("ghost"))
//        {
//            touchOther = true;
//        }
//    }
//    private void OnTriggerExit2D(Collider2D collision)
//    {
//        if (collision.CompareTag("ghost"))
//        {
//            touchOther = false;
//        }
//    }
//}
