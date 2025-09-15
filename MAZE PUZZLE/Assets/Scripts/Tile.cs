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

    public void OpenWall(Direction d , bool isOpen = true)
    {
        switch (d)
        {
            case Direction.top:
                if (isOpen) top = true;
                topWall.gameObject.SetActive(false); break;
            case Direction.bottom:
                if (isOpen) bottom = true;
                bottomWall.gameObject.SetActive(false); break;
            case Direction.left:
                if (isOpen) left = true;
                leftWall.gameObject.SetActive(false); break;
            case Direction.right:
                if (isOpen) right = true;
                rightWall.gameObject.SetActive(false); break;
        }
    }
    public float borderScale;
    public void ScaleWall(Direction d, bool isConner = false)
    {
        switch (d)
        {
            case Direction.top:
                topWall.transform.localScale += new Vector3(isConner? borderScale*2:0 , borderScale, 0);
                topWall.transform.position += new Vector3(0, borderScale/2, 0);
                break;

            case Direction.bottom:
                bottomWall.transform.localScale += new Vector3(isConner ? borderScale*2 : 0, borderScale, 0);
                bottomWall.transform.position += new Vector3(0, -borderScale/2, 0);
                break;
            case Direction.left:
                leftWall.transform.localScale += new Vector3(borderScale, isConner ? borderScale*2 : 0, 0);
                leftWall.transform.position += new Vector3(-borderScale/2, 0 , 0);
                break;
            case Direction.right:
                rightWall.transform.localScale += new Vector3(borderScale, isConner ? borderScale*2: 0, 0);
                rightWall.transform.position += new Vector3(borderScale/2, 0, 0);
                break;
        }
    }
}


