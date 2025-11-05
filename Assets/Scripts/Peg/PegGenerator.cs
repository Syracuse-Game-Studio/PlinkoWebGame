using UnityEngine;

/// <summary>
/// Generates the grid of pegs for the Plinko board
/// </summary>
public class PegGenerator : MonoBehaviour
{
    [Header("Peg Settings")]
    [SerializeField] private GameObject pegPrefab;
    [SerializeField] private int rows = 12;
    [SerializeField] private int pegsPerRow = 9;

    [Header("Spacing")]
    [SerializeField] private float horizontalSpacing = 1f;
    [SerializeField] private float verticalSpacing = 1f;
    [SerializeField] private float startHeight = 4f;

    [Header("Generation")]
    [SerializeField] private bool generateOnStart = true;
    [SerializeField] private Transform pegParent;

    private void Start()
    {
        if (generateOnStart)
        {
            GeneratePegs();
        }
    }

    [ContextMenu("Generate Pegs")]
    public void GeneratePegs()
    {
        // Clear existing pegs
        ClearPegs();

        if (pegParent == null)
        {
            GameObject parent = new GameObject("Pegs");
            pegParent = parent.transform;
        }

        for (int row = 0; row < rows; row++)
        {
            // Alternate between odd and even number of pegs per row
            int pegsInThisRow = pegsPerRow + (row % 2);
            float rowWidth = (pegsInThisRow - 1) * horizontalSpacing;
            float startX = -rowWidth / 2f;

            float yPosition = startHeight - (row * verticalSpacing);

            for (int col = 0; col < pegsInThisRow; col++)
            {
                float xPosition = startX + (col * horizontalSpacing);
                Vector3 pegPosition = new Vector3(xPosition, yPosition, 0f);

                GameObject peg = Instantiate(pegPrefab, pegPosition, Quaternion.identity, pegParent);
                peg.name = $"Peg_R{row}_C{col}";
            }
        }
    }

    [ContextMenu("Clear Pegs")]
    public void ClearPegs()
    {
        if (pegParent != null)
        {
            foreach (Transform child in pegParent)
            {
                DestroyImmediate(child.gameObject);
            }
        }
    }

    private void OnDrawGizmos()
    {
        // Visualize peg layout in editor
        Gizmos.color = Color.yellow;

        for (int row = 0; row < rows; row++)
        {
            int pegsInThisRow = pegsPerRow + (row % 2);
            float rowWidth = (pegsInThisRow - 1) * horizontalSpacing;
            float startX = -rowWidth / 2f;
            float yPosition = startHeight - (row * verticalSpacing);

            for (int col = 0; col < pegsInThisRow; col++)
            {
                float xPosition = startX + (col * horizontalSpacing);
                Gizmos.DrawWireSphere(new Vector3(xPosition, yPosition, 0f), 0.15f);
            }
        }
    }
}