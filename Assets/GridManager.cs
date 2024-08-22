using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int gridStartX;
    public int gridStartY;
    public int gridWidth = 16;   // Set the grid width
    public int gridHeight = 16;  // Set the grid height
    public bool[,] walkableGrid; // 2D array to represent walkable and non-walkable areas

    void Start()
    {
        // Initialize the walkable grid based on your maze structure
        walkableGrid = new bool[gridWidth, gridHeight];

        // Example: Initialize the grid with walkable and non-walkable cells
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                // Let's assume all cells are walkable for now
                walkableGrid[x, y] = true;
                Debug.Log($"Grid[{x},{y}] walkable: {walkableGrid[x, y]}");
            }
        }
    }

    public bool IsValidPosition(Vector2Int position)
    {
        // Check if the position is within bounds
        return position.x >= gridStartX && position.x < gridStartX + gridWidth && position.y >= gridStartY && position.y < gridStartY + gridHeight;
    }

    public bool IsWalkable(Vector2Int position)
    {
        // Check if the grid cell is walkable
        return walkableGrid[position.x - gridStartX, position.y - gridStartY];
    }
}
