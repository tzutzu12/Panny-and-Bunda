using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BabyPanda : MonoBehaviour
{
    public float moveSpeed = 1.0f;    // Speed of the panda's movement
    [SerializeField] private GameObject targetItem;    // The nearest item (leaves or bamboo)
    private bool isCaught = false;    // Has the player caught the panda?
    private float valueMultiplier = 1.0f; // Multiplier for item value
    [SerializeField] private Vector2Int gridPosition;  // The panda's current position in the grid
    private GridManager gridManager;  // Reference to your grid manager or maze controller
    private Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    void Start()
    {
        // Initialize grid manager reference and grid position
        gridManager = FindObjectOfType<GridManager>();
        gridPosition = WorldToGridPosition(transform.position);
    }

    void Update()
    {
        // Find the nearest item
        targetItem = FindNearestItem();

        // If there's a target item, move towards it using grid-based movement
        if (targetItem != null && !isCaught)
        {
            Vector2Int targetGridPosition = WorldToGridPosition(targetItem.transform.position);
            Vector2Int nextMove = GetNextMoveTowards(targetGridPosition);

            if (nextMove != gridPosition) // Move only if there's a valid next move
            {
                
                MoveToNextGridCell(nextMove);
            }
        }
    }

    GameObject FindNearestItem()
    {
        // Find all leaves and bamboo in the scene
        GameObject[] items = GameObject.FindGameObjectsWithTag("Collectable");

        GameObject nearestItem = null;
        float shortestDistance = Mathf.Infinity;

        foreach (GameObject item in items)
        {
            float distance = Vector2.Distance(transform.position, item.transform.position);
            Debug.Log($"Checking item {item.name} at distance {distance}");

            if (distance < shortestDistance && item.name != "BabyPanda")
            {
                shortestDistance = distance;
                nearestItem = item;
            }
        }

        if (nearestItem != null)
            Debug.Log($"Nearest item is {nearestItem.name}");

        return nearestItem;
    }

    Vector2Int GetNextMoveTowards(Vector2Int targetPosition)
    {
        // Implement simple BFS or directional checking to move towards the target position
        Vector2Int targetPos = gridPosition;
        float distance = float.MaxValue;
        foreach (var direction in directions)
        {
            Vector2Int newPos = gridPosition + direction;
            if (gridManager.IsValidPosition(newPos) && gridManager.IsWalkable(newPos))
            {
                float tempDistance = (new Vector3(newPos.x, newPos.y, 0) - targetItem.transform.position).sqrMagnitude;
                if (tempDistance < distance)
                {
                    distance = tempDistance;
                    targetPos = newPos;
                }
            }
        }
        return targetPos;
    }

    void MoveToNextGridCell(Vector2Int nextPosition)
    {
        Vector3 targetWorldPosition = GridToWorldPosition(nextPosition);

        //while ((targetWorldPosition - transform.position).sqrMagnitude > Mathf.Epsilon)
        //{
        //    transform.position = Vector3.MoveTowards(transform.position, targetWorldPosition, moveSpeed * Time.deltaTime);
        //    yield return null;
        //}
        Debug.Log("Happens");
        // Update grid position after moving
        gridPosition = nextPosition;
        transform.position = new Vector3(gridPosition.x, gridPosition.y, 0);
    }

    Vector2Int WorldToGridPosition(Vector3 worldPos)
    {
        // Convert world position to grid coordinates
        return new Vector2Int(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(worldPos.y));
    }

    Vector3 GridToWorldPosition(Vector2Int gridPos)
    {
        // Convert grid coordinates to world position
        return new Vector3(gridPos.x, gridPos.y, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // The player has caught the panda
            isCaught = true;
            valueMultiplier = 1.5f; // Increase value multiplier
        }
        else if (other.CompareTag("Collectable"))
        {
            // The panda reached a collectable item
            CollectItem collectItem = other.GetComponent<CollectItem>();
            if (collectItem != null)
            {
                collectItem.valueMultiplier = valueMultiplier; // Apply the multiplier
                Destroy(other.gameObject); // Destroy the item
            }
        }
    }
}
