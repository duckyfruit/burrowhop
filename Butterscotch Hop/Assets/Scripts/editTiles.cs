using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.IO;
[ExecuteInEditMode]


//set the level the tile belongs to
//check for a key input of an arrow key
//if the answewr is yes and the level is in edit mode
//if the way of the arrow is not an existing block
//create the new tile
public class editTiles : MonoBehaviour
{
    // Start is called before the first frame update
    public int levelNum = -1;

    public int tMesh;
    public int tObject;
    public int tType;

    public string tileType;
    public string tileMesh;
    public string tileObject;


    public Vector2 pos = new Vector2();
    public GameObject obj;
    public bool hasObject = false;

    private string objectPath = "Assets/Texts/objectList.txt";
    private string warpPath = "Assets/Texts/warpList.txt";
    private string meshPath = "Assets/Texts/meshList.txt";
    private string typePath = "Assets/Texts/typeList.txt";
    private string obstaclesPath = "Assets/Texts/obstaclesList.txt";
    private string pushPath = "Assets/Texts/pushList.txt";
    private string ediblePath = "Assets/Texts/edibleList.txt";


    
    // Update is called once per frame
    private void Start()
    {
        if (tObject == 0)
            hasObject = false;
    }
    public GameObject getLevel()
    {
        GameObject[] levels = GameObject.FindGameObjectsWithTag("level");
        for(int i = 0; i<levels.Length; i++)
        {
            if (levels[i].GetComponent<grid_creation>().levelNum == levelNum)
                return levels[i];
        }
        return null;
    }
    public Vector2 getPos()
    {
        return pos;
    }

    public string getTileMesh()
    {
        StreamReader reader = new StreamReader(meshPath);
        string line;
        line = reader.ReadLine();
        int len;
        
        if (int.TryParse(line, out len)) //correct format
        {
            int index = 0;
            while ((line = reader.ReadLine()) != null)
            {
                if (index == tMesh)
                    return line;
                index += 1;
            }
        }
        return "";
    }
    public string getTileType()
    {
        StreamReader reader = new StreamReader(typePath);
        string line;
        line = reader.ReadLine();
        int len;

        if (int.TryParse(line, out len)) //correct format
        {
            int index = 0;
            while ((line = reader.ReadLine()) != null)
            {
                if (index == tType)
                    return line;
                index += 1;
            }
        }
        return "";
    }

    public string getTileObject()
    {
        StreamReader reader = new StreamReader(objectPath);
        string line;
        line = reader.ReadLine();
        int len;

        if (int.TryParse(line, out len)) //correct format
        {
            int index = 0;
            while ((line = reader.ReadLine()) != null)
            {
                if (index == tObject)
                    return line;
                index += 1;
            }
        }
        return "";
    }
    public bool isImpassible()
    {
        StreamReader reader = new StreamReader(obstaclesPath);
        string line;
        line = reader.ReadLine();
        int len;

        if (int.TryParse(line, out len)) //correct format
        {
            while ((line = reader.ReadLine()) != null)
            {
                if ((getTileObject() == line) || (getTileType() == line))
                    return true;             
            }
        }
        return false;
    }

    public bool isWarp()
    {
        StreamReader reader = new StreamReader(warpPath);
        string line;
        line = reader.ReadLine();
        int len;

        if (int.TryParse(line, out len)) //correct format
        {
            while ((line = reader.ReadLine()) != null)
            {
                if(getTileObject() == line)
                {
                        return true;
                }
                    
            }
        }
        return false;
    }

    public bool isPlate()
    {
        //check if the tile has a pressure plate on it
        //if so, return true, if not, return false
        return true;
    } //to be completed

    public bool isNpc()
    {
        //return true if an NPC is on the tile
        //if not, return false
        return true;
    } //to be completed

    public bool isPushable()
    {
        StreamReader reader = new StreamReader(pushPath);
        string line;
        line = reader.ReadLine();
        int len;

        if (int.TryParse(line, out len)) //correct format
        {
            while ((line = reader.ReadLine()) != null)
            {
                if (getTileObject() == line)
                {
                    return true;
                }

            }
        }
        return false;
    }

    public bool isEdible()
    {
        StreamReader reader = new StreamReader(ediblePath);
        string line;
        line = reader.ReadLine();
        int len;

        if (int.TryParse(line, out len)) //correct format
        {
            while ((line = reader.ReadLine()) != null)
            {
                if (getTileObject() == line)
                {
                    return true;
                }

            }
        }
        return false;
    }

    public GameObject getObj()
    { return obj; }



    public int deleteObject()
    {
        int objNum = tObject;
        if(hasObject && obj)
        {
            DestroyImmediate(obj);
        }
            
        hasObject = false;
        tObject = 0;

        return objNum;
    }

    public void addObject(int objNum)
    {
        deleteObject();
        
        Vector3 spawn = this.transform.position;
        spawn.y += 1.0f;

        hasObject = true;
        tObject = objNum;

        if(GameObject.Find(getTileObject()))
        {
            obj = Instantiate(GameObject.Find(getTileObject()), spawn, this.transform.rotation);
            obj.transform.parent = getLevel().transform;
            if (isWarp())
            {
                obj.GetComponent<burrowWarp>().levelNum = levelNum;
            }
        }   
        else //incase the game object does not exist
        {
            hasObject = false;
            tObject = 0;
        }
      

    }

}
