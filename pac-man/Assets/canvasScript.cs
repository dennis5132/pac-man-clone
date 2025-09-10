using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class canvasScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void startgame()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void stopgame() 
    {
        Application.Quit();
    }
    public void menuStart()
    {
        SceneManager.LoadScene("menuScene");
    }
    public void controlStart()
    {
        SceneManager.LoadScene("controlsScene");
    }
}
