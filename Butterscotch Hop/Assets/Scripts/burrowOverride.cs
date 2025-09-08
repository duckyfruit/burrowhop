using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(burrowWarp))]
public class burrowOverride : Editor
{
    GameObject level; //level

    public int levelNum; //level
    

    public string[] burrows; //array of objects to put on tiles
    

    private burrowWarp burrowwarp;

    public GameObject nextBurrow;

    private int initBurrow;
    private int burrowLen;
    public override void OnInspectorGUI()
    {
        burrowwarp = (burrowWarp)target;
        level = burrowwarp.getLevel();

        if (burrows == null)
            burrowLen = 0;
        else
            burrowLen = burrows.Length;
        if(burrowLen != GameObject.FindGameObjectsWithTag("burrow").Length)
        {
            burrows = updateArray();
            initBurrow = burrowwarp.burrowNum;
        }
 

        // SETTING UP THE UI //
       
        burrowwarp.burrowNum = EditorGUILayout.Popup("burrow list", burrowwarp.burrowNum, burrows);
        burrowwarp.nextBurrow = (GameObject)(EditorGUILayout.ObjectField("next burrow", burrowwarp.nextBurrow, typeof(GameObject), true));

        //SETTING UP THE UI//

        if (initBurrow != burrowwarp.burrowNum) // if the selection changes
        {
            burrowwarp.nextBurrow = GameObject.Find(burrows[burrowwarp.burrowNum]);
            initBurrow = burrowwarp.burrowNum;
        }



    }

    public string[] updateArray() 
    {
       GameObject[] warps =  GameObject.FindGameObjectsWithTag("burrow");
       string[] newburrows = new string[warps.Length];
       for(int i = 0; i<warps.Length; i++)
        {
            newburrows[i] = warps[i].name;
        }
       return newburrows;

    }

  

}
