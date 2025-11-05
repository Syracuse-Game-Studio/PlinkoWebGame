using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Manages all UI elements and interactions for the Plinko game
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Main UI Panels")]
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject statsPanel;

    [Header("Gameplay UI")]
    [SerializeField] private TextMeshProUGUI balanceText;
    [SerializeField] private TextMeshProUGUI betAmountText;
    [SerializeField] private TextMeshProUGUI lastWinText;
    [SerializeField] private Slider betSlider;
    [SerializeField] private Button dropButton;
    [SerializeField] private Button increaseBetButton;
    [SerializeField] private Button decreaseBetButton;

    [Header("Statistics UI")]
    [SerializeField] private TextMeshProUGUI totalBetsText;
    [SerializeField] private TextMeshProUGUI totalWinsText;
    [SerializeField] private TextMeshProUGUI totalLossesText;
    [SerializeField] private TextMeshProUGUI netProfitText;
    [SerializeField] private TextMeshProUGUI ballsPlayedText;
    [SerializeField] private TextMeshProUGUI winRateText;

    [Header("Settings UI")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle sfxToggle;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown riskLevelDropdown;

    [Header("Notifications")]
    [SerializeField] private GameObject notificationPrefab;
    [SerializeField] private Transform notificationParent;
    [SerializeField] private float notificationDuration = 3f;

    [Header("Win Animation")]
    [SerializeField] private Animator winAnimator;
    [SerializeField] private TextMeshProUGUI bigWinText;
    [SerializeField] private float bigWinThreshold = 10f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SetupUI();
        ShowPanel("Gameplay");
    }

    private void SetupUI()
    {
        // Setup buttons
        if (dropButton != null)
            dropButton.onClick.AddListener(OnDropButtonClicked);

        if (increaseBetButton != null)
            increaseBetButton.onClick.AddListener(OnIncreaseBet);

        if (decreaseBetButton != null)
            decreaseBetButton.onClick.AddListener(OnDecreaseBet);

        // Setup bet slider
        if (betSlider != null)
        {
            betSlider.onValueChanged.AddListener(OnBetSliderChanged);
        }

        // Setup settings
        if (volumeSlider != null)
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        if (sfxToggle != null)
            sfxToggle.onValueChanged.AddListener(OnSFXToggled);

        if (musicToggle != null)
            musicToggle.onValueChanged.AddListener(OnMusicToggled);

        if (riskLevelDropdown != null)
            riskLevelDropdown.onValueChanged.AddListener(OnRiskLevelChanged);
    }

    public void UpdateGameplayUI(float balance, float betAmount, int activeBalls)
    {
        if (balanceText != null)
            balanceText.text = $"${balance:F2}";

        if (betAmountText != null)
            betAmountText.text = $"${betAmount:F2}";

        if (dropButton != null)
            dropButton.interactable = GameManager.Instance != null && GameManager.Instance.CanPlaceBet();
    }

    public void ShowWin(float winAmount, float multiplier)
    {
        if (lastWinText != null)
        {
            Color winColor = winAmount >= GameManager.Instance.CurrentBetAmount ? Color.green : Color.red;
            lastWinText.color = winColor;
            lastWinText.text = $"${winAmount:F2} ({multiplier}x)";

            StartCoroutine(PulseText(lastWinText));
        }

        // Big win animation
        if (multiplier >= bigWinThreshold && winAnimator != null)
        {
            PlayBigWinAnimation(winAmount, multiplier);
        }
    }

    private void PlayBigWinAnimation(float winAmount, float multiplier)
    {
        if (bigWinText != null)
        {
            bigWinText.text = $"BIG WIN!\n${winAmount:F2}";
            bigWinText.gameObject.SetActive(true);
        }

        if (winAnimator != null)
        {
            winAnimator.SetTrigger("BigWin");
        }

        StartCoroutine(HideBigWinAfterDelay(2f));
    }

    private IEnumerator HideBigWinAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (bigWinText != null)
            bigWinText.gameObject.SetActive(false);
    }

    private IEnumerator PulseText(TextMeshProUGUI text)
    {
        Vector3 originalScale = text.transform.localScale;
        Vector3 targetScale = originalScale * 1.2f;

        float duration = 0.3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            text.transform.localScale = Vector3.Lerp(originalScale, targetScale, Mathf.Sin(t * Mathf.PI));
            yield return null;
        }

        text.transform.localScale = originalScale;
    }

    public void UpdateStatisticsUI()
    {
        if (GameManager.Instance == null) return;

        var stats = GameManager.Instance.GetStatistics();

        if (totalBetsText != null)
            totalBetsText.text = $"${stats["TotalLosses"]:F2}";

        if (totalWinsText != null)
            totalWinsText.text = $"${stats["TotalWinnings"]:F2}";

        if (netProfitText != null)
        {
            float netProfit = stats["NetProfit"];
            netProfitText.text = $"${netProfit:F2}";
            netProfitText.color = netProfit >= 0 ? Color.green : Color.red;
        }

        if (ballsPlayedText != null)
            ballsPlayedText.text = stats["BallsPlayed"].ToString("F0");

        if (winRateText != null && stats["BallsPlayed"] > 0)
        {
            float winRate = (stats["TotalWinnings"] / stats["TotalLosses"]) * 100f;
            winRateText.text = $"{winRate:F1}%";
        }
    }

    public void ShowNotification(string message, Color color)
    {
        if (notificationPrefab != null && notificationParent != null)
        {
            GameObject notification = Instantiate(notificationPrefab, notificationParent);
            TextMeshProUGUI notifText = notification.GetComponentInChildren<TextMeshProUGUI>();

            if (notifText != null)
            {
                notifText.text = message;
                notifText.color = color;
            }

            StartCoroutine(DestroyNotificationAfterDelay(notification, notificationDuration));
        }
    }

    private IEnumerator DestroyNotificationAfterDelay(GameObject notification, float delay)
    {
        yield return new WaitForSeconds(delay);

        CanvasGroup canvasGroup = notification.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = notification.AddComponent<CanvasGroup>();

        float fadeTime = 0.5f;
        float elapsed = 0f;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = 1f - (elapsed / fadeTime);
            yield return null;
        }

        Destroy(notification);
    }

    public void ShowPanel(string panelName)
    {
        if (gameplayPanel != null)
            gameplayPanel.SetActive(panelName == "Gameplay");

        if (settingsPanel != null)
            settingsPanel.SetActive(panelName == "Settings");

        if (statsPanel != null)
            statsPanel.SetActive(panelName == "Stats");
    }

    // Button callbacks
    private void OnDropButtonClicked()
    {
        BallSpawner spawner = FindFirstObjectByType<BallSpawner>();
        if (spawner != null)
        {
            spawner.TrySpawnBall(Random.Range(-1f, 1f));
        }
    }

    private void OnIncreaseBet()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.IncreaseBet();
    }

    private void OnDecreaseBet()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.DecreaseBet();
    }

    private void OnBetSliderChanged(float value)
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetBetAmount(value);
    }

    private void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
    }

    private void OnSFXToggled(bool isOn)
    {
        AudioManager.Instance?.SetSFXEnabled(isOn);
    }

    private void OnMusicToggled(bool isOn)
    {
        AudioManager.Instance?.SetMusicEnabled(isOn);
    }

    private void OnRiskLevelChanged(int index)
    {
        SlotManager slotManager = FindFirstObjectByType<SlotManager>();
        if (slotManager != null)
        {
            // Regenerate slots with new risk level
            // You'll need to add this method to SlotManager
        }
    }

    public void OnResetButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetBalance();
            ShowNotification("Balance Reset!", Color.yellow);
        }
    }

    public void OnQuitButtonClicked()
    {
        Application.Quit();
    }
}