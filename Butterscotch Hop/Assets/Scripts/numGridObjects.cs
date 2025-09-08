using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
[ExecuteInEditMode]

public class numGridObjects : MonoBehaviour
{
    // Start is called before the first frame update
    public int numWarps = 0;

    public int numGridWarps()
    {
        return numWarps;
    }

    public void incrGridWarps()
    {
        numWarps += 1;
    }

}
