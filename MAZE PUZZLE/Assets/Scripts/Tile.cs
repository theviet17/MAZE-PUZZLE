using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public enum Direction
    {
        none,
        top,
        bottom, 
        left, 
        right,
    }
    public (int, int) mazePos;
    public bool visited { get; set; }
    public bool top  { get; set; }
    public bool bottom { get; set; }
    public bool left { get; set; }
    public bool right { get; set; }

    public GameObject topWall;
    public GameObject bottomWall;
    public GameObject leftWall;
    public GameObject rightWall;
    public TMP_Text cellPosition;

    public void OpenWall(Direction d , bool isDefault = false)
    {
        switch (d)
        {
            case Direction.top:
                top = true;
                topWall.gameObject.SetActive(false); break;
            case Direction.bottom:
                bottom = true;
                bottomWall.gameObject.SetActive(false); break;
            case Direction.left:
                left = true;
                leftWall.gameObject.SetActive(false); break;
            case Direction.right:
                right = true;
                rightWall.gameObject.SetActive(false); break;
        }
    }
}


