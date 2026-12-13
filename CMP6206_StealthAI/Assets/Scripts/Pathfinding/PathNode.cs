using UnityEngine;

public class PathNode
{
    // State and grid coordinates
    public bool walkable;
    public Vector3 worldPosition;
    public int gridX;
    public int gridY;

    // A* algorithm costs
    public int gCost;       // Distance from the starting node
    public int hCost;       // Heuristic: estimated distance to the target node
    public PathNode parent; // Previous node used to reconstruct the optimal path

    // Evaluation function: f(n) = g(n) + h(n)
    public int FCost => gCost + hCost;

    public PathNode(bool walkable, Vector3 worldPosition, int gridX, int gridY)
    {
        this.walkable = walkable;
        this.worldPosition = worldPosition;
        this.gridX = gridX;
        this.gridY = gridY;
    }
}