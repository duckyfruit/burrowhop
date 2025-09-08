using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteInEditMode]
public class burrowWarp : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject nextBurrow;
    public int levelNum;
    public int burrowNum;
    public string[] burrows;

    // Update is called once per frame
    void Update()
    {
        
    }
    public GameObject nextWarp()
    {
        return nextBurrow;
    }
    
    public GameObject getLevel()
    {
        GameObject[] levels = GameObject.FindGameObjectsWithTag("level");
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i].GetComponent<grid_creation>().levelNum == levelNum)
                return levels[i];
        }
        return null;
    }
 
}
