using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StartFinish : MonoBehaviour
{
    public int Lap;

    public TextMeshProUGUI LapText;
    public GameObject placementGameObject;
    Placements placementScript;
    // Start is called before the first frame update
    void Start()
    {
        placementScript = placementGameObject.GetComponent<Placements>();
        Lap = 1;
    }

    // Update is called once per frame
    void Update()
    {
        // if(Lap < 4)
        // {
        //     LapText.text = "Lap #" + Lap;
        // }
        

        // if(Lap == 4)
        // {
        //     //
        //     LapText.text = "Final Lap";
        // }

        // if (Lap == 5)
        // {
        //     //End the game somehow
        //     LapText.text = "Game End";
        // }
    }

    private void OnTriggerEnter(Collider other)
    {
        

        //check if the player has hit all of the checkpoints
        if (gameObject.name is "Finish Line" && other.gameObject.name is "PlayerSphere")
        {
            //Check the playerMovement script for all the checkpoint bools to be true
            if(GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().Checkpoint1 == true && GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().Checkpoint2 == true)
            {
                placementScript.raceGoing = false;
                // //increment Laps by 1 and reset
                // Lap++;
                // GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().Checkpoint1 = false;
                // GameObject.FindWithTag("Player").GetComponent<PlayerMovement>().Checkpoint2 = false;
            }
            
        }
    }
}
