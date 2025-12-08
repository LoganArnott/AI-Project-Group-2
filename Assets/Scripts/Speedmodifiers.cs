using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Speedmodifiers : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if(gameObject.tag is "Boost Pad")
        {
            //Determine what the car that hit the collider is based off the sphere name
            if(other.name is "PlayerSphere")
            {
                GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().speedmods = 1.25f;
                GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().timer = 0;
            }
            
            if(other.tag == "Racer")
            {
                other.gameObject.GetComponent<AdvancedMultiAgent>().speedmods = 1.5f;
                other.gameObject.GetComponent<AdvancedMultiAgent>().timer = 0;
            }
        }

        else if (gameObject.tag is "Oil Slick")
        {
            if (other.name is "PlayerSphere")
            {
                GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().speedmods = 0.5f;
                GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().timer = 0;

            }
            
            if(other.tag == "Racer")
            {
                other.gameObject.GetComponent<AdvancedMultiAgent>().speedmods = 0.5f;
                other.gameObject.GetComponent<AdvancedMultiAgent>().timer = 0;
            }
        }
    }
}
