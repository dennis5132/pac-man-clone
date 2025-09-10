using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class liveUIScript : MonoBehaviour
{
     [SerializeField]private int liveamount;
    public gameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.lives < liveamount)
        {
            Destroy(gameObject);
        }
    }
}
