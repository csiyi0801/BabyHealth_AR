using UnityEngine;
using TMPro;
using System.Linq;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Player Settings")]
    private int playerCount = 4;
    private const int MIN_PLAYERS = 1;
    private const int MAX_PLAYERS = 4;

    [Header("Score UI References (Panel_Game)")]
    public TextMeshProUGUI[] playerScoreTexts = new TextMeshProUGUI[4];

    [Header("Results Display References (Panel_Results)")]
    public TextMeshProUGUI[] rankTexts = new TextMeshProUGUI[4];
    public GameObject[] rankContainers = new GameObject[4];

    [Header("UI Panels")]
    public GameObject homePanel;
    public GameObject settingPanel;
    public GameObject tutorialPanel;
    public GameObject gamePanel;
    public GameObject resultsPanel;
    public GameObject arscanPanel;
    public GameObject aranimationPanel;
    public GameObject spinnerPanel;

    private GameObject[] allPanels;

    [Header("Manager References")]
    [SerializeField] private GameFlowManager gameFlowManager;

    [Header("Setting UI Reference")]
    public TextMeshProUGUI playerCountText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        allPanels = new GameObject[] { homePanel, settingPanel, tutorialPanel, gamePanel, resultsPanel, arscanPanel, aranimationPanel, spinnerPanel };
    }

    void Start()
    {
        if (gameFlowManager == null) gameFlowManager = GetComponent<GameFlowManager>();
        UpdatePlayerCountDisplay();
        ShowPanel(homePanel);
    }

    public int GetPlayerCount() => playerCount;

    // --- 核心面板切換功能 ---
    public void ShowPanel(GameObject panelToShow)
    {
        if (allPanels == null) return;

        foreach (GameObject panel in allPanels)
        {
            if (panel != null) panel.SetActive(false);
        }

        if (panelToShow != null)
        {
            panelToShow.SetActive(true);

            if (panelToShow == settingPanel) UpdatePlayerCountDisplay();

            // 回到遊戲面板時執行基本初始化
            if (panelToShow == gamePanel && gameFlowManager != null)
            {
                gameFlowManager.InitializeGamePanelState();
            }

            if (panelToShow == resultsPanel) ShowResults();
        }
    }

    // --- 排名邏輯 ---
    private void ShowResults()
    {
        if (gameFlowManager == null) return;

        int[] scores = gameFlowManager.GetPlayerScores();
        int currentCount = GetPlayerCount();

        var playerResults = scores.Select((score, index) => new { Id = index + 1, Score = score })
                                  .Take(currentCount)
                                  .OrderByDescending(p => p.Score)
                                  .ToList();

        for (int i = 0; i < rankContainers.Length; i++)
        {
            if (rankContainers[i] != null)
            {
                bool isVisible = i < currentCount;
                rankContainers[i].SetActive(isVisible);

                if (isVisible && rankTexts[i] != null)
                {
                    rankTexts[i].text = $"第 {i + 1} 名: 玩家 {playerResults[i].Id} — {playerResults[i].Score} 分";
                }
            }
        }
    }

    // --- 人數設定 ---
    private void UpdatePlayerCountDisplay()
    {
        if (playerCountText != null) playerCountText.text = "玩家人數：" + playerCount;
    }

    public void IncreasePlayerCount() { if (playerCount < MAX_PLAYERS) { playerCount++; UpdatePlayerCountDisplay(); } }
    public void DecreasePlayerCount() { if (playerCount > MIN_PLAYERS) { playerCount--; UpdatePlayerCountDisplay(); } }

    // --- 遊戲開始與重置邏輯 ---

    public void OnStartGameButtonClicked()
    {
        ShowPanel(gamePanel);
        if (gameFlowManager != null) gameFlowManager.StartNewGame();
    }

    public void PlayAgain()
    {
        ShowPanel(gamePanel);
        if (gameFlowManager != null) gameFlowManager.StartNewGame();
    }

    // --- 關鍵修改：回到主選單並徹底重置 ---
    public void BackToHome()
    {
        // 切換回主畫面
        ShowPanel(homePanel);

        // 執行重置 (時間、分數歸零)
        if (gameFlowManager != null)
        {
            gameFlowManager.StartNewGame();
        }

        Debug.Log("已回到主畫面並重置所有遊戲數據");
    }
}