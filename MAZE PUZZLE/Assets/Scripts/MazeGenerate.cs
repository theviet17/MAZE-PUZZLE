using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class MazeGenerate : MonoBehaviour
{
    [Header("Settings")]
    public int width = 10;
    public int height = 10;
    public const float cellSize = 1f; // thay đổi tương ứng với size tilePrefab, không có tác dụng nếu khác size của tilePrefab
    public Tile tilePrefab;                

    public Tile[,] grid;

    (int row, int col) startNode;
    (int row, int col) endNode;

    [HideInInspector] public bool isGened = false;

    [Header ("Combine")]
    [Tooltip ("Khi bắt đầu, tùy chọn combine mesh để thấy được sự khác biệt về fps với maze lớn")]
    public bool needCombineMesh = false;
    public float fps;

    static readonly (int dr, int dc, Tile.Direction dir, Tile.Direction opp)[] DIRS =
    {
     ( 1, 0, Tile.Direction.bottom, Tile.Direction.top),
     (-1, 0, Tile.Direction.top,    Tile.Direction.bottom),
     ( 0, 1, Tile.Direction.right,  Tile.Direction.left),
     ( 0,-1, Tile.Direction.left,   Tile.Direction.right),
    };

    void Start()
    {
        GenerateGrid();
        SetCam();
        Invoke("GenerateMaze", 1f);
    }
    private void Update()
    {
        if (!isGened) return;
        fps = 1f / Time.smoothDeltaTime;
    }
    void GenerateMaze()
    {
        int visitedCount = 0;

        DFS(startNode, ref visitedCount);

        if(needCombineMesh) GetComponent<MeshCombine>().CombineNow();

        isGened = true;

    }

    private bool DFS((int row, int col) node, ref int visitedCount)
    {
        int row = node.row, col = node.col;

        //if (row < 0 || col < 0 || row >= height || col >= width) return false;
        //if (grid[row, col].cell.visited) return false;

        grid[row, col].visited = true;

        visitedCount++;

        grid[row, col].cellPosition.text = null;

        if (visitedCount == width * height)
            return true;

        int[] order = WeightedDirOrder(row, col);////{ 0, 1, 2, 3 };
        //ShuffleDirIndices(order);

        for (int t = 0; t < 4; t++)
        {
            int k = order[t];


            int nrow = row + DIRS[k].dr;
            int ncol = col + DIRS[k].dc;

            if (nrow < 0 || ncol < 0 || nrow >= height || ncol >= width) continue;
            if (grid[nrow, ncol].visited) continue;

            grid[row, col].OpenWall(DIRS[k].dir);
            grid[nrow, ncol].OpenWall(DIRS[k].opp);

            if (DFS((nrow, ncol), ref visitedCount)) return true;
        }

        return false;
    }

    void GenerateGrid()
    {
        startNode = (0, 0);
        endNode = (height - 1, width - 1);

        grid = new Tile[height, width];

        float xOffset = (width - 1) * cellSize * 0.5f;
        float yOffset = (height - 1) * cellSize * 0.5f;

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                float worldX = col * cellSize - xOffset;
                float worldY = (height - 1 - row) * cellSize - yOffset;

                Tile t = Instantiate(
                    tilePrefab,
                    new Vector3(worldX, worldY, 0f),
                    Quaternion.identity, transform
                );

                t.cellPosition.text = $"{row},{col}";
                t.mazePos = (row, col);
                grid[row, col] = t;
                SetWall(row, col);
            }
        }
        grid[startNode.row, startNode.col].OpenWall(Tile.Direction.top, false);
        grid[endNode.row, endNode.col].OpenWall(Tile.Direction.bottom, false);

        GetComponent<MazePathFind>().character.transform.position = grid[startNode.row, startNode.col].transform.position;
    }

    void SetCam()
    {
        var cam = Camera.main;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        float halfH = height * cellSize * 0.5f;
        float halfW = width * cellSize * 0.5f;
        cam.orthographicSize = Mathf.Max(halfH, halfW / cam.aspect) * 1.3f;
    }
    
    int[] WeightedDirOrder(int row, int col)
    {
        int end_row = endNode.row, end_col = endNode.col;
        int diff_row = end_row - row, diff_col = end_col - col;

        float wAway = 1.2f, wOrth = 1.0f, wToward = 0.9f;
        float step = 0.15f; 

        float[] weight = new float[4];
        for (int i = 0; i < 4; i++)
        {
            int direction_row = DIRS[i].dr, direction_col = DIRS[i].dc;
            int dot = direction_row * diff_row + direction_col * diff_col;

            float baseW = (dot < 0) ? wAway : (dot > 0) ? wToward : wOrth;

            baseW *= 1f + Random.Range(-step, step);

            weight[i] = Mathf.Max(0.0001f, baseW);
        }

        List<int> pool = new List<int> { 0, 1, 2, 3 };
        int[] order = new int[4];
        for (int k = 0; k < 4; k++)
        {
            float total = 0f;
            foreach (var index in pool) total += weight[index];
            float r = Random.value * total, acc = 0f;

            int pick = pool[0];
            foreach (var index in pool)
            {
                acc += weight[index];
                if (r <= acc) { pick = index; break; }
            }
            order[k] = pick;
            pool.Remove(pick);
        }
        return order;
    }

    void SetWall(int row, int col)
    {
        if (row != endNode.row) grid[row, col].OpenWall(Tile.Direction.bottom, false);
        if (col != endNode.col) grid[row, col].OpenWall(Tile.Direction.right, false);

        if (row == 0 && col == 0)
        {
            grid[row, col].ScaleWall(Tile.Direction.top, true);
            grid[row, col].ScaleWall(Tile.Direction.left, true);
        }
        else if (row == 0 && col == endNode.col)
        {
            grid[row, col].ScaleWall(Tile.Direction.top, true);
            grid[row, col].ScaleWall(Tile.Direction.right, true);
        }
        else if (row == endNode.row && col == 0)
        {
            grid[row, col].ScaleWall(Tile.Direction.bottom, true);
            grid[row, col].ScaleWall(Tile.Direction.left, true);
        }
        else if (row == endNode.row && col == endNode.col)
        {
            grid[row, col].ScaleWall(Tile.Direction.bottom, true);
            grid[row, col].ScaleWall(Tile.Direction.right, true);
        }
        else
        {
            if (row == 0) grid[row, col].ScaleWall(Tile.Direction.top);
            else if (row == endNode.row) grid[row, col].ScaleWall(Tile.Direction.bottom);
            else if (col == 0) grid[row, col].ScaleWall(Tile.Direction.left);
            else if (col == endNode.col) grid[row, col].ScaleWall(Tile.Direction.right);
        }
    }


    void ShuffleDirIndices(int[] order)
    {
        for (int i = order.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (order[i], order[j]) = (order[j], order[i]);
        }
    }

}
