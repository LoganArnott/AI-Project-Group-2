using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoints : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.name is "Checkpoint1" && other.gameObject.name is "PlayerSphere")
        {
            GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().Checkpoint1 = true;
        }

        if (gameObject.name is "Checkpoint2" && other.gameObject.name is "PlayerSphere")
        {
            GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().Checkpoint2 = true;

        }
    }
}
