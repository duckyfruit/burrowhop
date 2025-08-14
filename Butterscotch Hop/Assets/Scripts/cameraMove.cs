using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraMove : MonoBehaviour
{
    public int currLevel = -1;
    GameObject[] levels;
    // Start is called before the first frame update
    void Start()
    {
        updateLevel(GameObject.FindGameObjectsWithTag("player")[0].GetComponent<characterMove>().currLevel);
        updateCamPos(GameObject.FindGameObjectsWithTag("player")[0].GetComponent<characterMove>().currLevel);
    }

    // Update is called once per frame
    void Update()
    {
        if (currLevel != GameObject.FindGameObjectsWithTag("player")[0].GetComponent<characterMove>().currLevel)
        {
            updateCamPos(GameObject.FindGameObjectsWithTag("player")[0].GetComponent<characterMove>().currLevel);
            updateLevel(GameObject.FindGameObjectsWithTag("player")[0].GetComponent<characterMove>().currLevel);
        }
            
    }

    public void updateLevel(int newLevel)
    {
        currLevel = newLevel;
    }
    public GameObject findLevel(int nextLevel)
    {
        levels = GameObject.FindGameObjectsWithTag("level");

        for(int i = 0; i < levels.Length; i++)
        {
            if (levels[i].GetComponent<grid_creation>().levelNum == nextLevel)
                return levels[i];
        }
        return null;
    }
    public void updateCamPos(int nextLevel)
    {
        GameObject newLevel = findLevel(nextLevel);
        this.transform.parent = newLevel.transform;
        Vector3 locPos = this.transform.localPosition;
        locPos.x = (((float)(newLevel.GetComponent<grid_creation>().xSize) - 1) / 2.0f);
        locPos.z = -(((float)(newLevel.GetComponent<grid_creation>().zSize) -1) / 1.25f);
        if(locPos.x > locPos.z)
            locPos.y = (((float)(newLevel.GetComponent<grid_creation>().xSize) - 1));
        else
            locPos.y = (((float)(newLevel.GetComponent<grid_creation>().zSize) - 1));
        this.transform.localPosition = locPos;
    }
}
