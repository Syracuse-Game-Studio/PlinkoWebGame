using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Enhanced game manager with betting system and statistics
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float initialBalance = 1000f;
    [SerializeField] private float defaultBetAmount = 10f;
    [SerializeField] private float minBetAmount = 1f;
    [SerializeField] private float maxBetAmount = 100f;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI balanceText;
    [SerializeField] private TextMeshProUGUI betAmountText;
    [SerializeField] private TextMeshProUGUI lastWinText;
    [SerializeField] private TextMeshProUGUI totalWinsText;
    [SerializeField] private TextMeshProUGUI totalLossesText;
    [SerializeField] private TextMeshProUGUI ballsPlayedText;

    [Header("Game State")]
    [SerializeField] private int maxActiveBalls = 5;

    private float currentBalance;
    private float currentBetAmount;
    private int activeBalls = 0;

    // Statistics
    private float totalWinnings = 0f;
    private float totalLosses = 0f;
    private int ballsPlayed = 0;
    private List<float> recentWins = new List<float>();

    public float CurrentBalance => currentBalance;
    public float CurrentBetAmount => currentBetAmount;
    public int ActiveBalls => activeBalls;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        currentBalance = initialBalance;
        currentBetAmount = defaultBetAmount;
        UpdateAllUI();
    }

    public bool CanPlaceBet()
    {
        return currentBalance >= currentBetAmount && activeBalls < maxActiveBalls;
    }

    public bool PlaceBet()
    {
        if (!CanPlaceBet())
        {
            Debug.LogWarning("Cannot place bet: insufficient balance or too many active balls");
            return false;
        }

        currentBalance -= currentBetAmount;
        totalLosses += currentBetAmount;
        activeBalls++;
        ballsPlayed++;

        UpdateAllUI();
        return true;
    }

    public void OnBallLandedInSlot(float multiplier)
    {
        float winAmount = currentBetAmount * multiplier;
        float profit = winAmount - currentBetAmount;

        currentBalance += winAmount;
        totalWinnings += winAmount;
        activeBalls--;

        recentWins.Add(profit);
        if (recentWins.Count > 10)
        {
            recentWins.RemoveAt(0);
        }

        // Display win message
        if (lastWinText != null)
        {
            string message = profit >= 0
                ? $"<color=green>+${winAmount:F2} ({multiplier}x)</color>"
                : $"<color=red>${winAmount:F2} ({multiplier}x)</color>";
            lastWinText.text = message;
        }

        Debug.Log($"Ball landed! Bet: ${currentBetAmount} | Multiplier: {multiplier}x | Won: ${winAmount} | Profit: ${profit:F2} | Balance: ${currentBalance:F2}");

        UpdateAllUI();
    }

    public void IncreaseBet()
    {
        currentBetAmount = Mathf.Min(currentBetAmount + 5f, maxBetAmount);
        UpdateAllUI();
    }

    public void DecreaseBet()
    {
        currentBetAmount = Mathf.Max(currentBetAmount - 5f, minBetAmount);
        UpdateAllUI();
    }

    public void SetBetAmount(float amount)
    {
        currentBetAmount = Mathf.Clamp(amount, minBetAmount, maxBetAmount);
        UpdateAllUI();
    }

    public void ResetBalance()
    {
        currentBalance = initialBalance;
        totalWinnings = 0f;
        totalLosses = 0f;
        ballsPlayed = 0;
        recentWins.Clear();
        UpdateAllUI();
    }

    private void UpdateAllUI()
    {
        if (balanceText != null)
        {
            balanceText.text = $"Balance: ${currentBalance:F2}";
        }

        if (betAmountText != null)
        {
            betAmountText.text = $"Bet: ${currentBetAmount:F2}";
        }

        if (totalWinsText != null)
        {
            totalWinsText.text = $"Total Won: ${totalWinnings:F2}";
        }

        if (totalLossesText != null)
        {
            totalLossesText.text = $"Total Bet: ${totalLosses:F2}";
        }

        if (ballsPlayedText != null)
        {
            ballsPlayedText.text = $"Balls: {ballsPlayed}";
        }
    }

    public Dictionary<string, float> GetStatistics()
    {
        return new Dictionary<string, float>
        {
            { "Balance", currentBalance },
            { "TotalWinnings", totalWinnings },
            { "TotalLosses", totalLosses },
            { "NetProfit", totalWinnings - totalLosses },
            { "BallsPlayed", ballsPlayed },
            { "AverageWin", ballsPlayed > 0 ? totalWinnings / ballsPlayed : 0f }
        };
    }
}