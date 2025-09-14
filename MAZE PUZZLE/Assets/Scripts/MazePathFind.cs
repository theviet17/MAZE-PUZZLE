using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazePathFind : MonoBehaviour
{
    MazeGenerate m_mazeGenerate;
    public GameObject character;
    private void Start()
    {
        m_mazeGenerate = GetComponent<MazeGenerate>();

    }

    public void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            CharacterControll();
        }
    }
    Tween movingTween;
    int drawStartIndex = 0;
    List<Vector3> path = new List<Vector3>();
    public void CharacterControll()
    {
        if(!m_mazeGenerate.isGened ) return;
        movingTween.Kill();

        var start = WorldToGrid(character.transform.position);

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 100)) return;

        Vector3 world = hit.point;
        world.z = 0f;
        var target = WorldToGrid(world);

        List<(int row, int col)> A = AStar(start, target);

        drawStartIndex = 0;
        path = new List<Vector3>();

        for (int i = 0; i < A.Count; i++)
        {
            var node = A[i];
            if (i == 0) path.Add(character.transform.position);
            else if (i == A.Count - 1) path.Add(world);
            else path.Add(GridToWorldCenter(A[i]));
        }
        movingTween = character.transform.DOPath(path.ToArray(), 0.2f * path.Count).SetEase(Ease.Linear)
            .OnWaypointChange(OnReachedWaypoint)
            .OnComplete(() => drawStartIndex = path.Count - 1);
    }
    void OnReachedWaypoint(int wpIndex)
    {
        drawStartIndex = Mathf.Clamp(wpIndex + 1, 0, path.Count - 1);
    }

   
    public List<(int row, int col)> AStar ((int row, int col) startNode,(int row, int col) endNode)
    {
        Tile[,] grid = m_mazeGenerate.grid;
        int height = m_mazeGenerate.height, width = m_mazeGenerate.width;

        // gScore & parent để truy vết
        int[,] gScore = new int[height, width];
        (int, int)[,] parent = new (int r, int c)[height, width];

        // Reset
        for (int r = 0; r < height; r++)
        {
            for (int c = 0; c < width; c++)
            {
                grid[r, c].visited = false;
                gScore[r, c] = int.MaxValue;
            }
                
        }

        int H_cost(int row, int col) => Math.Abs(row - endNode.row) + Math.Abs(col - endNode.col);

        var open = new List<(int row, int col, int cost)>();

        gScore[startNode.row, startNode.col] = 0;
        parent[startNode.row, startNode.col] = startNode;

        open.Add((startNode.row, startNode.col, H_cost(startNode.row, startNode.col)));

        int[] dr = { -1, 1, 0, 0 }; // lên, xuống, trái, phải
        int[] dc = { 0, 0, -1, 1 };

        while (open.Count > 0)
        {
            int best = 0;
            for (int i = 1; i < open.Count; i++)
            {
                var a = open[i];
                var b = open[best];
                if (a.cost < b.cost || (a.cost == b.cost && gScore[a.row, a.col] > gScore[b.row, b.col]))
                    best = i;
            }

            var currentNode = open[best];
            open.RemoveAt(best);

            if (grid[currentNode.row, currentNode.col].visited) continue;
            grid[currentNode.row, currentNode.col].visited = true;

            if (currentNode.row == endNode.row && currentNode.col == endNode.col)
                return Reconstruct(parent, startNode, endNode);

            for (int k = 0; k < 4; k++)
            {
                if (k == 0 &&  !grid[currentNode.row, currentNode.col].top ) continue;
                if (k == 1 &&  !grid[currentNode.row, currentNode.col].bottom) continue;
                if (k == 2 &&  !grid[currentNode.row, currentNode.col].left) continue;
                if (k == 3 &&  !grid[currentNode.row, currentNode.col].right) continue;
   

                int nrow = currentNode.row + dr[k], ncol = currentNode.col + dc[k];
                if (nrow < 0 || ncol < 0 || nrow >= height || ncol >= width) continue;
                if (grid[nrow, ncol].visited) continue;


                int tentative = gScore[currentNode.row, currentNode.col] + 1;
                if (tentative < gScore[nrow, ncol])
                {
                    gScore[nrow, ncol] = tentative;
                    parent[nrow, ncol] = (currentNode.row, currentNode.col);
                    int f = tentative + H_cost(nrow, ncol);
                    open.Add((nrow, ncol, f));
                }
            }
        }
        return null;
    }

    private List<(int row, int col)> Reconstruct((int row, int col)[,] parent, (int row, int col) startNode, (int row, int col) endNode)
    {
        var path = new List<(int, int)>();
        var currentNode = endNode;
        while (!(currentNode.row == startNode.row && currentNode.col == startNode.col))
        {
            path.Add(currentNode);
            currentNode = parent[currentNode.row, currentNode.col];
        }
        path.Add(startNode);
        path.Reverse();
        return path;
    }

    (int row, int col) WorldToGrid(Vector3 world)
    {
        float xOffset = (m_mazeGenerate.width - 1) * m_mazeGenerate.cellSize * 0.5f;
        float yOffset = (m_mazeGenerate.height - 1) * m_mazeGenerate.cellSize * 0.5f;

        int col = Mathf.RoundToInt((world.x + xOffset) / m_mazeGenerate.cellSize);
        int inv = Mathf.RoundToInt((world.y + yOffset) / m_mazeGenerate.cellSize);
        int row = m_mazeGenerate.height - 1 - inv;

        // Chặn biên
        col = Mathf.Clamp(col, 0, m_mazeGenerate.width - 1);
        row = Mathf.Clamp(row, 0, m_mazeGenerate.height - 1);
        return (row, col);
    }

    Vector3 GridToWorldCenter((int row, int col) rc)
    {
        float xOffset = (m_mazeGenerate.width - 1) * m_mazeGenerate.cellSize * 0.5f;
        float yOffset = (m_mazeGenerate.height - 1) * m_mazeGenerate.cellSize * 0.5f;

        float worldX = rc.col * m_mazeGenerate.cellSize - xOffset;
        float worldY = (m_mazeGenerate.height - 1 - rc.row) * m_mazeGenerate.cellSize - yOffset;
        return new Vector3(worldX, worldY, character.transform.position.z);
    }
    void OnDrawGizmos()
    {
        if (path == null || path.Count < 2) return;

        int startIdx = Application.isPlaying ? drawStartIndex : 0;

        Gizmos.color = Color.blue;
        for (int i = startIdx; i < path.Count - 1; i++)
        {
            Vector3 a = path[i];
            Vector3 b = path[i + 1];
            Gizmos.DrawLine(a, b);
        }

        // Vẽ điểm cuối màu đỏ
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(path[path.Count - 1], 0.1f);
    }
}
