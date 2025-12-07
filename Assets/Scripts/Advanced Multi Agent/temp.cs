using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class temp : MonoBehaviour
{
    public GameObject gameObj;

    // Update is called once per frame
    void Update()
    {
       Debug.Log(Vector3.Distance(this.transform.position, gameObj.transform.position));
    }
}
