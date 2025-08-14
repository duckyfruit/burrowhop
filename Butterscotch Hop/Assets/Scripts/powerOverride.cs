using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

[CustomEditor(typeof(foodPower))]
public class powerOverride : Editor
{
    private foodPower foodpower;

    public string[] powerList; //array of all the powers
    private string powerPath = "Assets/Texts/powerList.txt"; //location of power file
    private int initPower;
    private bool updated = false;
    public override void OnInspectorGUI()
    {
        foodpower = (foodPower)target;
        if (!updated)
        {
            powerList = updateArray(powerPath);
            setString();
            initPower = foodpower.powerNum;
        }

        // SETTING UP THE UI //
        foodpower.powerNum = EditorGUILayout.Popup("power list", foodpower.powerNum, powerList);
        // SETTING UP THE UI //

        if (initPower != foodpower.powerNum)
        {
            setString();
            initPower = foodpower.powerNum;
        }
    }
    public string[] updateArray(string path) //create an array from the text file
    {
        updated = true;
        StreamReader reader = new StreamReader(path);
        string line;
        line = reader.ReadLine();
        int len;
        if (int.TryParse(line, out len))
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

    public void setString()
    {
        foodpower.power = powerList[foodpower.powerNum];
    }


}
