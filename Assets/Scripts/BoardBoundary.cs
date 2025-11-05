using UnityEngine;

/// <summary>
/// Creates invisible boundaries to contain the plinko board
/// </summary>
public class BoardBoundary : MonoBehaviour
{
    [Header("Boundary Settings")]
    [SerializeField] private float boardWidth = 10f;
    [SerializeField] private float boardHeight = 15f;
    [SerializeField] private float wallThickness = 0.5f;
    [SerializeField] private Vector2 boardCenter = Vector2.zero;

    [Header("Physics")]
    [SerializeField] private PhysicsMaterial2D wallPhysicsMaterial;

    private void Start()
    {
        CreateBoundaries();
    }

    [ContextMenu("Create Boundaries")]
    private void CreateBoundaries()
    {
        // Clear existing boundaries
        foreach (Transform child in transform)
        {
            DestroyImmediate(child.gameObject);
        }

        // Left wall
        CreateWall("LeftWall",
            new Vector2(boardCenter.x - boardWidth / 2f, boardCenter.y),
            new Vector2(wallThickness, boardHeight));

        // Right wall
        CreateWall("RightWall",
            new Vector2(boardCenter.x + boardWidth / 2f, boardCenter.y),
            new Vector2(wallThickness, boardHeight));

        // Bottom wall (optional, if you want to catch balls that miss slots)
        CreateWall("BottomWall",
            new Vector2(boardCenter.x, boardCenter.y - boardHeight / 2f),
            new Vector2(boardWidth, wallThickness));
    }

    private void CreateWall(string wallName, Vector2 position, Vector2 size)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.SetParent(transform);
        wall.transform.position = position;
        wall.layer = LayerMask.NameToLayer("Default");

        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = size;

        if (wallPhysicsMaterial != null)
        {
            collider.sharedMaterial = wallPhysicsMaterial;
        }

        // Optional: Add a sprite renderer to visualize walls
        // SpriteRenderer renderer = wall.AddComponent<SpriteRenderer>();
        // renderer.color = new Color(1, 1, 1, 0.1f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        // Draw boundary outline
        Vector3 topLeft = new Vector3(boardCenter.x - boardWidth / 2f, boardCenter.y + boardHeight / 2f, 0f);
        Vector3 topRight = new Vector3(boardCenter.x + boardWidth / 2f, boardCenter.y + boardHeight / 2f, 0f);
        Vector3 bottomLeft = new Vector3(boardCenter.x - boardWidth / 2f, boardCenter.y - boardHeight / 2f, 0f);
        Vector3 bottomRight = new Vector3(boardCenter.x + boardWidth / 2f, boardCenter.y - boardHeight / 2f, 0f);

        Gizmos.DrawLine(topLeft, topRight);
        Gizmos.DrawLine(topRight, bottomRight);
        Gizmos.DrawLine(bottomRight, bottomLeft);
        Gizmos.DrawLine(bottomLeft, topLeft);
    }
}