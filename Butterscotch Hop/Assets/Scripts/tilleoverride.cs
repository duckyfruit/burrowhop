using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

[CustomEditor(typeof(editTiles))]
public class tilleoverride : Editor
{
    // Start is called before the first frame update
    
    GameObject level; //level
    Vector2 nextTile; //position of the next tile

    public string[] tObjects; //array of objects to put on tiles
    public string[] tMeshes;
    public string[] tTypes;
    
    
    private string objectPath = "Assets/Texts/objectList.txt";
    private string meshPath = "Assets/Texts/meshList.txt";
    private string typePath = "Assets/Texts/typeList.txt";

    private bool updated = false;

    private editTiles edittiles;

    private int initMesh;
    private int initObject;
    private int initType;

    public override void OnInspectorGUI()
    {
        edittiles = (editTiles)target;
        level = edittiles.getLevel();
        

        if (!updated)
        {
            tObjects = updateArray(objectPath);
            tMeshes = updateArray(meshPath);
            tTypes = updateArray(typePath);
            initMesh = edittiles.tMesh;
            initObject = edittiles.tObject;
            initType = edittiles.tType;
        }
           

        // SETTING UP THE UI //
        edittiles.pos = EditorGUILayout.Vector2Field("position", edittiles.pos); 
        edittiles.tMesh = EditorGUILayout.Popup("tile mesh", edittiles.tMesh, tMeshes);
        edittiles.tObject = EditorGUILayout.Popup("tile object",edittiles.tObject, tObjects);
        edittiles.tType = EditorGUILayout.Popup("tile type", edittiles.tType, tTypes);
        //SETTING UP THE UI//

        


        if (GUILayout.Button("up"))
        {
            nextTile = edittiles.pos;
            nextTile.y += 1;

            updateMesh(edittiles, nextTile);

            Selection.activeGameObject = level.GetComponent<grid_creation>().getTile(nextTile);

        }
        else if (GUILayout.Button("left"))
        {
            nextTile = edittiles.pos;
            nextTile.x -= 1;

            updateMesh(edittiles, nextTile);

            Selection.activeGameObject = level.GetComponent<grid_creation>().getTile(nextTile);

        }
        else if (GUILayout.Button("right"))
        {
            nextTile = edittiles.pos;
            nextTile.x += 1;

            updateMesh(edittiles, nextTile);

            Selection.activeGameObject = level.GetComponent<grid_creation>().getTile(nextTile);
        }
        else if (GUILayout.Button("down"))
        {
            nextTile = edittiles.pos;
            nextTile.y -= 1;
        
            updateMesh(edittiles, nextTile);

            Selection.activeGameObject = level.GetComponent<grid_creation>().getTile(nextTile);
        }
        else
        {
            if (level != null) //make sure the tile has a level, if it doesn't then it means it's a building block
            {
                if (initMesh != edittiles.tMesh)
                {
                    level.GetComponent<grid_creation>().changeTile(edittiles.pos, GameObject.Find(tMeshes[edittiles.tMesh]));
                    edittiles = level.GetComponent<grid_creation>().getTile(edittiles.pos).GetComponent<editTiles>();
                    Selection.activeGameObject = level.GetComponent<grid_creation>().getTile(edittiles.pos);
                    initMesh = edittiles.tMesh;
                }
                if (initObject != edittiles.tObject)
                {
                    addObject(edittiles, edittiles.tObject);
                    initObject = edittiles.tObject;
                }
                
            }
        }
        setString();

    }

    public string[] updateArray(string path) //create an array from the text file
    {
        updated = true;
        StreamReader reader = new StreamReader(path);
        string line;
        line = reader.ReadLine();
        int len;
        if(int.TryParse(line, out len))
        {
            
            string[] array = new string[len];
            int index = 0;
            // Read line by line
            while ((line = reader.ReadLine()) != null)
            {
                array[index] = line;
                index += 1;
            }

            return array;
        }
        else
            return null;
    }

    public void addObject(editTiles edittiles, int lastObject) //add object to the tile 
    {
        if (edittiles.hasObject)
            edittiles.deleteObject();
        Vector3 spawn = edittiles.transform.position;
        spawn.y += 1.0f;
        if (GameObject.Find(tObjects[lastObject]))
        {
            edittiles.obj = Instantiate(GameObject.Find(tObjects[lastObject]), spawn, edittiles.transform.rotation);
            edittiles.obj.transform.parent = level.transform;
            edittiles.hasObject = true;
            if(edittiles.isWarp())
            {
                edittiles.obj.GetComponent<burrowWarp>().levelNum = level.GetComponent<grid_creation>().levelNum;
                edittiles.obj.name =  level.GetComponent<grid_creation>().levelNum + "B" + level.GetComponent<numGridObjects>().numGridWarps();
                level.GetComponent<numGridObjects>().incrGridWarps();
            }
        }
    }

    public void updateMesh(editTiles edittiles, Vector2 nextTile)
    {
        if (!(level.GetComponent<grid_creation>().gridDict.ContainsKey(nextTile)))
        {
            level.GetComponent<grid_creation>().addTile(nextTile, GameObject.Find(tMeshes[edittiles.tMesh]));
        }
        else
        {
            level.GetComponent<grid_creation>().changeTile(nextTile, GameObject.Find(tMeshes[edittiles.tMesh]));
        }

    }

    public void setString()
    {
        edittiles.tileType = tTypes[edittiles.tType];
        edittiles.tileMesh = tMeshes[edittiles.tMesh];
        edittiles.tileObject = tObjects[edittiles.tObject];
    }
}
