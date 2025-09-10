using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    public int eatenPellets;
    public int lives;
    public int eatenGhosts;

    public float fearLength;
    public float chaseLength;
    public float scatterLength;

    public movementScript pacmove, redmove, bluemove, pinkmove, orangemove;
    public controlScript controlscript;
    public TextMeshProUGUI textMesh;

    public static int level;
    public static int score;

    // Start is called before the first frame update
    void Start()
    {
        fearLength *= Mathf.Pow(0.97f, level);
        scatterLength *= Mathf.Pow(0.97f, level);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (eatenPellets >= 288)
        {
            level += 1;
            SceneManager.LoadScene("SampleScene");
        }
        textMesh.text = score.ToString();
    }
    public void lifeloss()
    {
        pacmove.startUp();
        redmove.startUp();
        bluemove.startUp();
        pinkmove.startUp();
        orangemove.startUp();
        controlscript.animator.SetBool("defeat", true);
        lives -= 1;
        Debug.Log(lives);
        if (lives < 1)
        {
            level = 0;
            lives = 3;
            score = 0;
            SceneManager.LoadScene("lossScreen");
        }
        float animationTime = 0;
        while (animationTime < 90)
        {
            animationTime += Time.deltaTime;
        }
        if (animationTime >= 90)
        {
            controlscript.animator.SetBool("defeat", false);
        }
    }

    public void ghostEat()
    {
        eatenGhosts++;
        if (eatenGhosts == 1)
        {
            score += 200;
        }
        if (eatenGhosts == 2)
        {
            score += 400;
        }
        if (eatenGhosts == 3)
        {
            score += 800;
        }
        if (eatenGhosts >= 4)
        {
            score += 1600;
        }
    }
}
