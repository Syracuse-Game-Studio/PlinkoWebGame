using UnityEngine;

/// <summary>
/// Manages all slots and their multiplier distribution
/// </summary>
public class SlotManager : MonoBehaviour
{
    [Header("Slot Generation")]
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private int numberOfSlots = 9;
    [SerializeField] private float slotWidth = 1f;
    [SerializeField] private float slotHeight = 1.5f;
    [SerializeField] private float slotYPosition = -6f;

    [Header("Multiplier Distribution")]
    [SerializeField] private MultiplierPreset multiplierPreset = MultiplierPreset.Balanced;
    [SerializeField] private float[] customMultipliers;

    [Header("Visual Settings")]
    [SerializeField] private Gradient multiplierColorGradient;
    [SerializeField] private bool useGradientColors = true;

    private Transform slotParent;

    public enum MultiplierPreset
    {
        Balanced,       // 0.5x, 1x, 2x, 5x, 10x, 5x, 2x, 1x, 0.5x
        HighRisk,       // 0.2x, 0.5x, 1x, 2x, 20x, 2x, 1x, 0.5x, 0.2x
        LowRisk,        // 0.8x, 1x, 1.2x, 1.5x, 2x, 1.5x, 1.2x, 1x, 0.8x
        Extreme,        // 0.1x, 0.3x, 0.5x, 1x, 50x, 1x, 0.5x, 0.3x, 0.1x
        Custom          // Use custom multipliers array
    }

    private void Start()
    {
        GenerateSlots();
    }

    [ContextMenu("Generate Slots")]
    public void GenerateSlots()
    {
        ClearSlots();

        if (slotParent == null)
        {
            GameObject parent = new GameObject("Slots");
            slotParent = parent.transform;
        }

        float[] multipliers = GetMultiplierArray();

        // Adjust if mismatch
        if (multipliers.Length != numberOfSlots)
        {
            Debug.LogWarning($"Multipliers array length ({multipliers.Length}) doesn't match number of slots ({numberOfSlots}). Adjusting...");
            numberOfSlots = multipliers.Length;
        }

        float totalWidth = numberOfSlots * slotWidth;
        float startX = -totalWidth / 2f + slotWidth / 2f;

        for (int i = 0; i < numberOfSlots; i++)
        {
            float xPosition = startX + (i * slotWidth);
            Vector3 slotPosition = new Vector3(xPosition, slotYPosition, 0f);

            GameObject slot = Instantiate(slotPrefab, slotPosition, Quaternion.identity, slotParent);
            slot.name = $"Slot_{i}_({multipliers[i]}x)";

            SlotController slotController = slot.GetComponent<SlotController>();
            if (slotController != null)
            {
                slotController.SetMultiplier(multipliers[i]);

                if (useGradientColors)
                {
                    float normalizedValue = (float)i / (numberOfSlots - 1);
                    Color slotColor = multiplierColorGradient.Evaluate(normalizedValue);
                    slotController.SetColor(slotColor);
                }
            }

            // Adjust collider size
            BoxCollider2D collider = slot.GetComponent<BoxCollider2D>();
            if (collider != null)
            {
                collider.size = new Vector2(slotWidth * 0.9f, slotHeight);
            }

            // Adjust visual size
            Transform visual = slot.transform.Find("Visual");
            if (visual != null)
            {
                visual.localScale = new Vector3(slotWidth * 0.9f, slotHeight, 1f);
            }
        }
    }

    [ContextMenu("Clear Slots")]
    public void ClearSlots()
    {
        if (slotParent != null)
        {
            foreach (Transform child in slotParent)
            {
                DestroyImmediate(child.gameObject);
            }
        }
    }

    private float[] GetMultiplierArray()
    {
        switch (multiplierPreset)
        {
            case MultiplierPreset.Balanced:
                return new float[] { 0.5f, 1f, 2f, 5f, 10f, 5f, 2f, 1f, 0.5f };

            case MultiplierPreset.HighRisk:
                return new float[] { 0.2f, 0.5f, 1f, 2f, 20f, 2f, 1f, 0.5f, 0.2f };

            case MultiplierPreset.LowRisk:
                return new float[] { 0.8f, 1f, 1.2f, 1.5f, 2f, 1.5f, 1.2f, 1f, 0.8f };

            case MultiplierPreset.Extreme:
                return new float[] { 0.1f, 0.3f, 0.5f, 1f, 50f, 1f, 0.5f, 0.3f, 0.1f };

            case MultiplierPreset.Custom:
                if (customMultipliers != null && customMultipliers.Length > 0)
                {
                    return customMultipliers;
                }
                else
                {
                    Debug.LogWarning("Custom multipliers not set. Using balanced preset.");
                    return new float[] { 0.5f, 1f, 2f, 5f, 10f, 5f, 2f, 1f, 0.5f };
                }

            default:
                return new float[] { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f };
        }
    }

    private void OnDrawGizmos()
    {
        // Visualize slots in editor
        Gizmos.color = Color.cyan;

        float totalWidth = numberOfSlots * slotWidth;
        float startX = -totalWidth / 2f + slotWidth / 2f;

        for (int i = 0; i < numberOfSlots; i++)
        {
            float xPosition = startX + (i * slotWidth);
            Vector3 slotPosition = new Vector3(xPosition, slotYPosition, 0f);
            Gizmos.DrawWireCube(slotPosition, new Vector3(slotWidth * 0.9f, slotHeight, 0f));
        }
    }
}