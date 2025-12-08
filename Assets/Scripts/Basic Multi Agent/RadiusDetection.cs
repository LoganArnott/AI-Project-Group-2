using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadiusDetection : MonoBehaviour
{
    public List<GameObject> racersInRadius = new List<GameObject>();
    public List<GameObject> OtherMultiAgents = new List<GameObject>();
    public List<GameObject> racersToAvoid = new List<GameObject>();
    Vector3 destination;
	float distance;
    bool avoidRacer = false;

    // Racer enters radius
    void OnTriggerEnter(Collider col)
    {
        if(col.gameObject.tag == "Racer")
        {
            if(racersToAvoid.Count <= 0)
            {
                racersInRadius.Add(col.gameObject);
            }
            else
            {
                for(int i = 0; i < racersToAvoid.Count; i++)
                {
                    if(col.gameObject == racersToAvoid[i])
                    {
                        avoidRacer = true;
                    }
                }
                if(!avoidRacer)
                {
                    racersInRadius.Add(col.gameObject);
                }
                avoidRacer = false;
            }
        }
        if(col.name == "PlayerSphere")
        {
            racersInRadius.Add(col.gameObject);
        }
    }

    // Racer exits radius
    void OnTriggerExit(Collider col)
    {
        if(col.gameObject.tag == "Racer")
        {
            for(int i = 0; i < racersInRadius.Count; i++)
            {
                if(col.gameObject == racersInRadius[i])
                {
                    racersInRadius.RemoveAt(i);
                }
            }
        }
    }

    public void AvoidRacer(GameObject avoidObj)
    {
        racersToAvoid.Add(avoidObj);
    }
}
