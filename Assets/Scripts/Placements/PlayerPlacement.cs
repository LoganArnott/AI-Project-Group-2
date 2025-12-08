using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPlacement : MonoBehaviour
{
    public GameObject placementGameObject;
    Placements placementScript;
    public List<GameObject> checkPoints = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        placementScript = placementGameObject.GetComponent<Placements>();
        placementScript.UpdateCheckpointAmount(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if(checkPoints.Count > 0)
        {
            placementScript.UpdateCheckpointDistance(this.gameObject, (int)Vector3.Distance(this.transform.position, checkPoints[0].transform.position));
        }
    }

    void OnTriggerEnter(Collider col)
    {
        if(col.tag == "Checkpoint" && checkPoints.Count > 0)
        {
            placementScript.UpdateCheckpointAmount(this.gameObject);
            checkPoints.RemoveAt(0);
        }
    }
}
