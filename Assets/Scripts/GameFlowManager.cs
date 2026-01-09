using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameFlowManager : MonoBehaviour
{
    [Header("Player References")]
    public Button[] playerButtons = new Button[4];

    [Header("Action Buttons (Scan/Spinner)")]
    public Button[] actionButtons = new Button[2];

    [Header("Independent Button")]
    public Button resultsButton;

    [Header("Selection Settings")]
    public float scaleUpFactor = 1.2f;

    private int selectedPlayerIndex = -1;
    private int[] playerScores = new int[4];

    [Header("Panel References")]
    public GameObject arScanPanel;
    public GameObject spinnerPanel;
    public GameObject resultsPanel;

    [Header("Spinner Animation Settings")]
    public RectTransform spinnerImage;

    [Header("Timer Settings")]
    public TextMeshProUGUI timerText;
    private float currentTime = 0f;
    private bool isTimerRunning = false;

    void Update()
    {
        if (isTimerRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public int[] GetPlayerScores()
    {
        return playerScores;
    }
    public void StartNewGame()
    {
        Debug.Log("執行大重置：時間歸零、分數歸零");
        currentTime = 0f;
        isTimerRunning = true;

        for (int i = 0; i < playerScores.Length; i++)
        {
            playerScores[i] = 0;
        }

        // 執行 UI 的初始化（顯示人數、更新文字等）
        InitializeGamePanelState();
    }

    // 每次回到 Panel_Game 都會執行的更新，但不重置時間
    public void InitializeGamePanelState()
    {
        int currentPlayers = UIManager.Instance.GetPlayerCount();

        for (int i = 0; i < playerButtons.Length; i++)
        {
            if (playerButtons[i] != null)
            {
                playerButtons[i].gameObject.SetActive(i < currentPlayers);
                UpdateScoreDisplay(i);
            }
        }

        SetActionButtonsEnabled(false);
        if (resultsButton != null) resultsButton.interactable = true;
        ResetPlayerScales();
        selectedPlayerIndex = -1;

        // 確保計時器在遊戲中是持續跑的
        isTimerRunning = true;
    }

    private void UpdateScoreDisplay(int index)
    {
        if (UIManager.Instance.playerScoreTexts != null && index < UIManager.Instance.playerScoreTexts.Length && UIManager.Instance.playerScoreTexts[index] != null)
        {
            UIManager.Instance.playerScoreTexts[index].text = playerScores[index].ToString() + " 分";
        }
    }

    public void AddScoreToSelectedPlayer(int amount)
    {
        // 只有當 selectedPlayerIndex 不是 -1 (代表有選人) 時才加分
        if (selectedPlayerIndex != -1)
        {
            playerScores[selectedPlayerIndex] += amount;

            // 強制更新 UI 文字
            UpdateScoreDisplay(selectedPlayerIndex);

            Debug.Log($"玩家 {selectedPlayerIndex + 1} 原始分數更新為: {playerScores[selectedPlayerIndex]}");
        }
        else
        {
            Debug.LogWarning("未選擇玩家，無法加分！");
        }
    }

    private void SetActionButtonsEnabled(bool isEnabled)
    {
        foreach (Button btn in actionButtons)
        {
            if (btn != null) btn.interactable = isEnabled;
        }
    }

    private void ResetPlayerScales()
    {
        foreach (Button btn in playerButtons)
        {
            if (btn != null) btn.transform.localScale = Vector3.one;
        }
    }

    public void SelectPlayer(int playerIndex)
    {
        if (selectedPlayerIndex == playerIndex)
        {
            selectedPlayerIndex = -1;
            ResetPlayerScales();
            SetActionButtonsEnabled(false);
        }
        else
        {
            selectedPlayerIndex = playerIndex;
            ResetPlayerScales();
            playerButtons[playerIndex].transform.localScale = Vector3.one * scaleUpFactor;
            SetActionButtonsEnabled(true);
        }
    }

    public void PerformAction(string actionName)
    {
        const string RESULTS_SCENE_NAME = "ResultsScene";
        const string AR_SCAN_NAME = "ARScanScene";
        const string SPINNER_NAME = "SpinnerScene";

        bool isResultsAction = (actionName == RESULTS_SCENE_NAME);

        if (!isResultsAction && selectedPlayerIndex == -1)
        {
            Debug.LogError("請先點擊選擇一位玩家!");
            return;
        }

        GameObject targetPanel = null;
        if (actionName == AR_SCAN_NAME) targetPanel = arScanPanel;
        else if (actionName == SPINNER_NAME) targetPanel = spinnerPanel;
        else if (isResultsAction)
        {
            targetPanel = resultsPanel;
            isTimerRunning = false;
        }

        if (targetPanel != null)
        {
            UIManager.Instance.ShowPanel(targetPanel);
            if (actionName == SPINNER_NAME) StartSpinning();
        }
    }

    public void StartSpinning()
    {
        if (spinnerImage == null) return;
        spinnerImage.localRotation = Quaternion.identity;
        float randomDegree = Random.Range(1080f, 1800f);
        StartCoroutine(SpinRoutine(randomDegree));
    }

    private System.Collections.IEnumerator SpinRoutine(float totalDegree)
    {
        float duration = 3.0f;
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float curve = 1 - Mathf.Pow(1 - t, 3);
            float angle = curve * totalDegree;
            spinnerImage.localRotation = Quaternion.Euler(0, 0, -angle);
            yield return null;
        }
        spinnerImage.localRotation = Quaternion.Euler(0, 0, -totalDegree);
        UIPopupManager popup = FindObjectOfType<UIPopupManager>();
        if (popup != null) popup.ShowRandomEvent();
    }
}