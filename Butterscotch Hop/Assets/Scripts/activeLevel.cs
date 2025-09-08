using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class activeLevel : MonoBehaviour
{
    // Start is called before the first frame update
    private GameObject rabbit;
    public int currLevel = 0;
    private GameObject[] levels;
    void Start()
    {
        rabbit = GameObject.FindWithTag("player");
        currLevel = rabbit.GetComponent<characterMove>().getLevel();
        levels = GameObject.FindGameObjectsWithTag("level");
        sortLevels();
        deactivateLevels();
    }

    // Update is called once per frame
    void Update()
    {
        if(currLevel != rabbit.GetComponent<characterMove>().getLevel())
        {
            //deactivateLevel(currLevel); 
            currLevel = rabbit.GetComponent<characterMove>().getLevel();
            activateLevel(currLevel + 1);
        }
    }
    public void deactivateLevels()
    {

        for (int i = 0; i < levels.Length; i++)
        {
            if (i == 0 || i == 1)
            {
                levels[i].SetActive(true);
            }
            else
            {
                levels[i].SetActive(false);
            }
        } 
    }
    public void sortLevels()
    {
        GameObject temp;
        int lowestNum = 0;
        //O(n^2 selection sorting algorithm because I don't care)
        for (int i = 0; i < levels.Length; i++)
        {
            lowestNum = i;
            for(int j = i; j < levels.Length; j++)
            {
                if (levels[j].GetComponent<grid_creation>().getLevelNum() < levels[i].GetComponent<grid_creation>().getLevelNum())
                    lowestNum = j;
            }
            temp = levels[i];
            levels[i] = levels[lowestNum];
            levels[lowestNum] = temp;
        }
    }
    public void activateLevel(int levelNum)
    {
        if(0 <= levelNum && levelNum < levels.Length)
            levels[levelNum].SetActive(true);
    }
    public void deactivateLevel(int levelNum)
    {
        if (0 <= levelNum && levelNum < levels.Length)
            levels[levelNum].SetActive(false);
    }
}
