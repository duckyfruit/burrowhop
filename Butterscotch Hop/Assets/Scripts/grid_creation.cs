using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
[ExecuteInEditMode]

public class grid_creation:MonoBehaviour
{
    [System.Serializable]
    public class gridData //gridData type contains the position of the tile and the gameobject the tile corresponds to
    {
        [SerializeField]
        public Vector2 gridpos;
        [SerializeField]
        public GameObject obj;
    }



    // Start is called before the first frame update
    public int zSize = 5; //Width of the Grid
    public int xSize = 5; //Height of the Grid
    public int levelNum = 0; //Which level we are on
    public GameObject[] tile; //The tiles to be created (soon to be an array)
    private float tileSize = 1; //Size of each Tile
    private Vector3 pos; //position of the level
    private Vector3 newPos; //new position of the tile
    private GameObject[] tiles; //array of tiles for getting all the gameobjects with the tag tile

    [SerializeField]
    public List<gridData> grid = new List<gridData>(); //list of all the tiles for debugging purposes

    public Dictionary<Vector2, gridData> gridDict = new Dictionary<Vector2, gridData>(); //dictionary grid; maps positionn of tiles to data type gridData

    [InspectorButton("OnButtonClicked")] //button for creating the grid
    public bool set;

    [Range(0,1)] //slider for resetting the grid
    public int restart;

    [Range(0, 1)] //slider for resetting the grid with an inputted array
    public int inputArray;

    [TextAreaAttribute] //textarea for the array
    public string tileArray;



    // Update is called once per frame
    void Update()
    {
        pos = this.transform.position;
        updateDict(); //update the dictionary to reflect what is in the list
        checkList(); //check the list for any deleted game objects
       
    }


    private void OnButtonClicked()
    {
        if (restart == 1)
        {
            deleteGrid();
            Vector2 tilePos = new Vector2();
            if (inputArray == 1)
            {
                
                for(int i = 0; i < tileArray.Length; i++)
                {
                    if(tileArray[i].Equals('\n')) //if there is a new line, move to the next row 
                    {
                        tilePos.y += 1;
                        tilePos.x = 0;
                    }
                   // else if()
                    else
                    {
                        int index;
                        if(int.TryParse(tileArray[i].ToString(), out index))
                        addTile(tilePos,index);

                        tilePos.x += 1;
                    }
                }
            }
            else
            {
                resetGrid();
            }
        }
        else
        refreshGrid();

    }
    public gridData getGridData(Vector2 pos) //get the grid data of a tile from a position
    {
        gridData temp;
       
        if (gridDict.TryGetValue(pos, out temp))
            return temp;
        else
            return null;
    }
    public GameObject getTile(Vector2 pos) //get a tile from a position
    {
        if(getGridData(pos) != null)
            return getGridData(pos).obj;
        else return null;
    }
    
    public int getLevelNum()
    { return levelNum;  }
    public int deleteTile(Vector2 pos) //delete the tile
    {
        int objNum = getGridData(pos).obj.GetComponent<editTiles>().deleteObject();
        DestroyImmediate(getGridData(pos).obj);
        grid.Remove(getGridData(pos));
        gridDict.Remove(pos);
        return objNum;
    }


    public void setTile(GameObject obj, Vector2 pos, gridData grid) //set the properties of the tile
    {
        grid.gridpos = pos;
        grid.obj = obj;
        obj.GetComponent<editTiles>().levelNum = levelNum;
        obj.GetComponent<editTiles>().pos = pos;
    }

    public GameObject addTile(Vector2 tilePos, int index) //add a new tile with index
    {

        newPos.x = pos.x + tileSize * tilePos.x;
        newPos.z = pos.z + tileSize * tilePos.y;
        newPos.y = pos.y;
        GameObject newTile;
        if(index == -1)
           newTile = Instantiate(randomTile(), newPos, tile[0].transform.rotation);
        else
           newTile = Instantiate(tile[index], newPos, tile[index].transform.rotation);

        newTile.transform.parent = this.transform;
        gridData newGrid = new gridData();

        setTile(newTile, tilePos, newGrid);

        gridDict.Add(tilePos, newGrid);
        grid.Add(newGrid);

        return newTile;
    }

    public GameObject addTile(Vector2 tilePos, GameObject t) //add tile with game object
    {
        newPos.x = pos.x + tileSize * tilePos.x;
        newPos.z = pos.z + tileSize * tilePos.y;
        newPos.y = pos.y;
        GameObject newTile;
        newTile = Instantiate(t, newPos, t.transform.rotation);

        newTile.transform.parent = this.transform;
        gridData newGrid = new gridData();

        setTile(newTile, tilePos, newGrid);

        gridDict.Add(tilePos, newGrid);
        grid.Add(newGrid);

        return newTile;

    }

    public void changeTile(Vector2 tilePos, GameObject t) //change the tile type 
    {
        deleteTile(tilePos);
        addTile(tilePos, t);
    }


    public void updateDict() //update the dictionary to have everything in list
    {
        for (int i = 0; i < grid.Count; i++) //go through the grid list and add them to the dictionary
        {
            if (!gridDict.ContainsKey(grid[i].gridpos))
            {
                gridDict.Add(grid[i].gridpos, grid[i]);
            }
        }
    }

    public void checkList() //check if elements have been deleted from list
    {
        float newXSize = 0;
        float newZSize = 0;
        for (int i = 0; i < grid.Count; i++) //go through the grid list and add them to the dictionary
        {
            if (grid[i].obj == null)
            {
                gridDict.Remove(grid[i].gridpos);
                grid.Remove(grid[i]);
            }
            else
            {
                if (grid[i].gridpos.x > newXSize)
                    newXSize = grid[i].gridpos.x;
                if (grid[i].gridpos.y > newZSize)
                    newZSize = grid[i].gridpos.y;
            }
                
        }
        if(restart == 0)
        {
            xSize = (int)(newXSize + 1);
            zSize = (int)(newZSize + 1);
        }
        
        tiles = GameObject.FindGameObjectsWithTag("tile"); //check all the tiles and add any that may have been missed
        //make sure the tiles are not already in the array (to be programmed)
        for(int i = 0; i < tiles.Length; i++)
        {
            if((tiles[i].GetComponent<editTiles>().levelNum == levelNum) && (!gridDict.ContainsKey(tiles[i].GetComponent<editTiles>().pos)))
            {
                gridData newGrid = new gridData();
                setTile(tiles[i], tiles[i].GetComponent<editTiles>().pos, newGrid);
                gridDict.Add(tiles[i].GetComponent<editTiles>().pos, newGrid);
                grid.Add(newGrid);
            }
        }
    }

    public void refreshGrid() //refresh the grid dictionary and array
    {
        Vector2 tempPos;
        GameObject tempMesh;
        tiles = GameObject.FindGameObjectsWithTag("tile"); //check all the tiles and add any that may have been missed
        for (int i = 0; i < tiles.Length; i++)
        {
            if (tiles[i].GetComponent<editTiles>().levelNum == levelNum)
            {
                tempPos = tiles[i].GetComponent<editTiles>().pos; //get the position of the tile
                tempMesh = GameObject.Find(tiles[i].GetComponent<editTiles>().getTileMesh()); //get the original mesh of the tile 
                int objNum = deleteTile(tempPos); //get the object number of what was inhabitting that space
                addTile(tempPos, tempMesh).GetComponent<editTiles>().addObject(objNum); //add the tile back and any object that was on it previously
            }
        }
    }

    public void resetGrid() //reset the grid completely using the X and Z values
    {
        deleteGrid();

        for (int x = 0; x < (int)(xSize); x++) //loop through and create the tiles given the original input
        {
            for (int z = 0; z < (int)(zSize); z++)
            {
                Vector2 tilePos = new Vector2(); //new tile position vector
                tilePos.x = x;
                tilePos.y = z; //interesting

                if (!gridDict.ContainsKey(tilePos)) //if the key is not in the dictionary
                {
                    addTile(tilePos,-1); //add the tile to the list and dictionary
                }

            }
        }
    }

    public void deleteGrid() //delete the entire grid
    {

        for (int i = 0; i < grid.Count; i++) 
        {
            if (grid[i].obj)
            {
                grid[i].obj.GetComponent<editTiles>().deleteObject();
                DestroyImmediate(grid[i].obj);
            }
        }
        gridDict.Clear();
        grid.Clear();
    }

    public GameObject randomTile() //gets a random tile
    {
        return tile[Random.Range(0, tile.Length)];
    }


}



