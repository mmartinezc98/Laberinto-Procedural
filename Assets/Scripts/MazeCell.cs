using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeCell : MonoBehaviour
{
    #region VARIABLES

    public bool isVisited = false;
    public GameObject cellObj;
    public MazeCell (int x, int y, GameObject obj) { cellObj=obj; } //constructor

    #endregion

    public void RemoveWall(string wallName)
    {
        Transform wall = cellObj.transform.Find(wallName);
        if ( wall != null)
        {
            wall.gameObject.SetActive(false); //se desactiva
        }
        
    }
}