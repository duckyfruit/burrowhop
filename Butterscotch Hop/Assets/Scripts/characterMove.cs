using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class characterMove : MonoBehaviour
{
    public int currLevel = 0;
    public Vector3 curPos = new Vector3();
    public Vector2 nextPos = new Vector2();
    public int keyWait = 20;
    public GameObject currTile;
    public int charDir = 0;
    //0 is up
    //1 is right
    //2 is down
    //3 is left

    private int counter = 0;
    private editTiles tileObject;
    private grid_creation gridObject;
    

    //this script should just move the player and handle falling off the map 
    //player should be a child of the level gameobject
    //get which tile the player is on
    //if a key is pressed and the next movement option is not available, stop the player
    //else, move the player to that spot on the grid
    void Start()
    {
        //get the current position of the player hmm
        curPos.x = (int)(this.transform.localPosition.x);
        curPos.z = (int)(this.transform.localPosition.z);
        curPos.y = this.transform.localPosition.y;

        nextPos.x = curPos.x;
        nextPos.y = curPos.z;
    }

    // Update is called once per frame
    void Update()
    {
      movePlayer();
    }

    public void movePlayer()
    {
        getGrid();
        getTile();

        if (Input.GetKey("up") || Input.GetKey(KeyCode.W))
        {
            
            if (counter >= keyWait) //
            {
                nextPos.y += 1; //move the position of the player
                charDir = 1;
                if (checkMovement(nextPos))
                {
                    curPos.z += 1;
                    this.transform.localPosition = curPos;
                    GameObject.FindGameObjectsWithTag("bunny")[0].transform.rotation = Quaternion.Euler(0, 90, 0);
                    counter = 0;
                    
                   
                }
               
            }
            else
            {
                counter += 1;
            }
            
        }
        else if (Input.GetKey("down") || Input.GetKey(KeyCode.S))
        {
            if (counter >= keyWait)
            {
                nextPos.y -= 1;
                charDir = 3;
                if (checkMovement(nextPos))
                {
                    curPos.z -= 1;
                    this.transform.localPosition = curPos;
                    GameObject.FindGameObjectsWithTag("bunny")[0].transform.rotation = Quaternion.Euler(0, -90, 0);
                    counter = 0;

                }    
            }
            else
            {
                counter += 1;
            }
            
        }
        else if (Input.GetKey("left") || Input.GetKey(KeyCode.A))
        {
            if (counter >= keyWait)
            {
                nextPos.x -= 1;
                charDir = 4;
                if (checkMovement(nextPos))
                {
                    curPos.x -= 1;
                    this.transform.localPosition = curPos;
                    GameObject.FindGameObjectsWithTag("bunny")[0].transform.rotation = Quaternion.Euler(0, 0, 0);
                    counter = 0;
                    
                }
        
            }
            else
            {
                counter += 1;
            }
            
        }
        else if (Input.GetKey("right") || Input.GetKey(KeyCode.D))
        {
            if (counter >= keyWait)
            {
                nextPos.x += 1;
                charDir = 2;
                if (checkMovement(nextPos))
                {
                    curPos.x += 1;
                    this.transform.localPosition = curPos;
                    GameObject.FindGameObjectsWithTag("bunny")[0].transform.rotation = Quaternion.Euler(0, 180, 0);
                    counter = 0;
                }
    
            }
            else
            {
                counter += 1;
            }
            
        }

        nextPos.x = curPos.x;
        nextPos.y = curPos.z;
        
    } //move the player on the current grid

    public int getLevel()
    { return currLevel; }
    public void movePlayer(Vector3 pos)
    {
        curPos.x = (int)(pos.x);
        curPos.z = (int)(pos.z);
        nextPos.x = curPos.x;
        nextPos.y = curPos.z;
        this.transform.localPosition = curPos;
    }//move the player to a new location with a vector (new grid)
    public void getGrid()
    {
        GameObject[] levels = GameObject.FindGameObjectsWithTag("level"); 
        for(int i = 0; i < levels.Length; i++)
        {
            if (levels[i].GetComponent<grid_creation>().levelNum == currLevel)
            {
                gridObject = levels[i].GetComponent<grid_creation>();
                return;
            }
                
        }
       
    }
    public void getGrid(int index)
    {
        GameObject[] levels = GameObject.FindGameObjectsWithTag("level");
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i].GetComponent<grid_creation>().levelNum == index)
            {
                gridObject = levels[i].GetComponent<grid_creation>();
                return;
            }

        }

    }
    public editTiles playerTile()
    {
        return tileObject;
    }
    public void getTile()
    {
        if (currTile != null)
            tileObject = currTile.GetComponent<editTiles>();
        else tileObject = null;
    }
    public void getTile(Vector2 pos)
    {
        if (gridObject.getTile(pos) != null)
            tileObject = gridObject.getTile(pos).GetComponent<editTiles>();
        else tileObject = null;

    }
    public bool checkMovement(Vector2 pos) //check if the player can move into a square
    {
        getGrid(); //get the grid
        getTile(pos); //get the tile

        if (tileObject == null)
        {
            return false;
        }

        return this.GetComponent<characterInteract>().tileCheck(); //conduct all tile checks
    }

    void OnTriggerStay(Collider other)
    { currTile = other.gameObject; }
}
