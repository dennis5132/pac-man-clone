using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class spawnNodes : MonoBehaviour
{
    int numtospawn = 28;
    public float spawnOffset = 0.3f;
    public float currentSpawnOffset;
    // Start is called before the first frame update
    void Start()
    {
        if (gameObject.name == "node")
        {
            currentSpawnOffset = spawnOffset;
            for (int i = 0; i < numtospawn; i++)
            {
                GameObject clone = Instantiate(gameObject, new Vector3(transform.position.x, transform.position.y + currentSpawnOffset, 0),quaternion.identity);
                currentSpawnOffset += spawnOffset;
            }

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
