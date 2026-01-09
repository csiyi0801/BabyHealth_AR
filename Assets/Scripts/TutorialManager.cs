using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    // ====== Panel 管理所需引用 ======
    [Header("Panel Manager References")]
    public UIManager uiManager; // 引用 UIManager 腳本
    public GameObject gamePanel; // 遊戲 Panel (Panel_Game) 物件

    [Header("UI References")]
    // 將 TutorialScene 中的 Image_TutorialContent 拖到這裡
    public Image tutorialImage;
    // 將 Text_Description 拖到這裡
    public TextMeshProUGUI descriptionText;
    // 將左右切換按鈕拖到這裡
    public Button nextButton;
    public Button prevButton;
    // 將「進入遊戲」按鈕拖到這裡
    public Button enterGameButton;

    // 將新手教學圖片拖到這裡
    [Header("Tutorial Data")]
    public Sprite[] tutorialSteps;
    // 將對應的步驟文字輸入到這裡
    [TextArea(3, 10)]
    public string[] stepDescriptions;

    private int currentStep = 0;

    void Start()
    {
        // 確保步驟資料長度一致
        if (tutorialSteps.Length != stepDescriptions.Length)
        {
            Debug.LogError("教學圖片和文字描述的數量不匹配！請檢查 Inspector 設定。");

            // 發生錯誤時禁用所有按鈕
            SetNavigationButtonsEnabled(false);
            if (enterGameButton != null) enterGameButton.interactable = false;

            return;
        }

        // 初始化顯示第一步
        UpdateTutorialDisplay();
    }

    // 設定導航按鈕的啟用/禁用狀態
    private void SetNavigationButtonsEnabled(bool isEnabled)
    {
        if (nextButton != null) nextButton.interactable = isEnabled;
        if (prevButton != null) prevButton.interactable = isEnabled;
    }

    private void UpdateTutorialDisplay()
    {
        if (currentStep >= 0 && currentStep < tutorialSteps.Length)
        {
            // 顯示圖片
            if (tutorialImage != null) tutorialImage.sprite = tutorialSteps[currentStep];

            // 顯示文字
            if (descriptionText != null)
                descriptionText.text = $"步驟 {currentStep + 1} / {tutorialSteps.Length}: \n" + stepDescriptions[currentStep];

            // 教學按鈕啟用/禁用邏輯
            if (prevButton != null)
            {
                // 第一頁禁用上一步
                prevButton.interactable = (currentStep > 0);
            }

            if (nextButton != null)
            {
                // 最後一頁禁用下一步
                nextButton.interactable = (currentStep < tutorialSteps.Length - 1);
            }

            // 「進入遊戲」按鈕邏輯：只在最後一頁啟用
            if (enterGameButton != null)
            {
                enterGameButton.interactable = (currentStep == tutorialSteps.Length - 1);
            }
        }
    }

    // 公開方法：切換到下一步
    public void NextStep()
    {
        if (currentStep < tutorialSteps.Length - 1)
        {
            currentStep++;
            UpdateTutorialDisplay();
        }
    }

    // 公開方法：切換到上一步
    public void PrevStep()
    {
        if (currentStep > 0)
        {
            currentStep--;
            UpdateTutorialDisplay();
        }
    }

    // 處理「進入遊戲」按鈕，切換到 Game Panel
    public void ExitTutorial()
    {
        if (gamePanel != null)
        {
            UIManager.Instance.ShowPanel(gamePanel);
            Debug.Log("新手教學完成，切換到遊戲畫面 (Game Panel)。");
        }
        else
        {
            Debug.LogError("無法切換到遊戲畫面：UIManager 或 Game Panel 參考遺失！");
        }
    }
}