using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Enhanced ball spawner with betting integration
/// </summary>
public class BallSpawner : MonoBehaviour
{
    [Header("Ball Settings")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private float spawnHeight = 5f;

    [Header("Spawn Range")]
    [SerializeField] private float spawnRangeX = 2f;
    [SerializeField] private bool allowManualDrop = true;
    [SerializeField] private bool clickToDropAnywhere = true;

    [Header("Auto Drop (Optional)")]
    [SerializeField] private bool autoDropEnabled = false;
    [SerializeField] private float autoDropInterval = 2f;

    [Header("UI References")]
    [SerializeField] private Button dropButton;

    private float autoDropTimer = 0f;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;

        if (dropButton != null)
        {
            dropButton.onClick.AddListener(OnDropButtonClicked);
        }
    }

    private void Update()
    {
        // Manual drop with mouse click
        if (allowManualDrop)
        {
            if (Input.GetMouseButtonDown(0))
            {
                // Check if clicking on UI
                if (!UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    if (clickToDropAnywhere)
                    {
                        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                        TrySpawnBall(mousePos.x);
                    }
                    else
                    {
                        TrySpawnBall(0f);
                    }
                }
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                TrySpawnBall(0f);
            }
        }

        // Auto drop
        if (autoDropEnabled && GameManager.Instance != null)
        {
            autoDropTimer += Time.deltaTime;
            if (autoDropTimer >= autoDropInterval)
            {
                TrySpawnBall(Random.Range(-spawnRangeX, spawnRangeX));
                autoDropTimer = 0f;
            }
        }

        // Update button state
        UpdateDropButton();
    }

    private void OnDropButtonClicked()
    {
        TrySpawnBall(Random.Range(-spawnRangeX / 2f, spawnRangeX / 2f));
    }

    public void TrySpawnBall(float xPosition)
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager not found!");
            return;
        }

        if (!GameManager.Instance.CanPlaceBet())
        {
            Debug.LogWarning("Cannot spawn ball: insufficient balance or too many active balls");
            return;
        }

        if (GameManager.Instance.PlaceBet())
        {
            SpawnBall(xPosition);
        }
    }

    private void SpawnBall(float xPosition)
    {
        // Clamp position within spawn range
        xPosition = Mathf.Clamp(xPosition, -spawnRangeX, spawnRangeX);

        Vector3 spawnPosition = new Vector3(xPosition, spawnHeight, 0f);
        GameObject ball = Instantiate(ballPrefab, spawnPosition, Quaternion.identity);

        Debug.Log($"Ball spawned at x: {xPosition}");
    }

    private void UpdateDropButton()
    {
        if (dropButton != null && GameManager.Instance != null)
        {
            dropButton.interactable = GameManager.Instance.CanPlaceBet();
        }
    }

    private void OnDrawGizmos()
    {
        // Visualize spawn range in editor
        Gizmos.color = Color.green;
        Vector3 leftPoint = new Vector3(-spawnRangeX, spawnHeight, 0f);
        Vector3 rightPoint = new Vector3(spawnRangeX, spawnHeight, 0f);
        Gizmos.DrawLine(leftPoint, rightPoint);
        Gizmos.DrawWireSphere(Vector3.up * spawnHeight, 0.2f);
    }
}