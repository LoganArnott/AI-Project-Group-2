using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Speedmodifiers : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
        if(gameObject.tag is "Boost Pad")
        {
            //Determine what the car that hit the collider is based off the sphere name
            if(other.name is "PlayerSphere")
            {
                GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().speedmods = 1.5f;
                GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().timer = 0;
            }
            
        }

        else if (gameObject.tag is "Oil Slick")
        {
            if (other.name is "PlayerSphere")
            {
                GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().speedmods = 0.5f;
                GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().timer = 0;

            }

        }

         
    }
}
