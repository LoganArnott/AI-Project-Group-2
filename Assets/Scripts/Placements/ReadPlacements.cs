using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;

public class ReadPlacements : MonoBehaviour
{
    public StreamReader sr;
    public TMP_Text placementsText;
    string placementsString = "";

    // Start is called before the first frame update
    void Start()
    {
        sr = new StreamReader(Application.dataPath + "/" + "Placements.txt");
        for(int i = 0; i < 10; i++)
        {
            placementsString += sr.ReadLine() + "\n";
        }
        sr.Close();
        placementsText.text = placementsString;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
