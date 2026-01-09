using UnityEngine;
using TMPro;

public class UIPopupManager : MonoBehaviour
{
    public GameObject situationPanel;
    public TextMeshProUGUI situationTitleText;
    public TextMeshProUGUI situationDescriptionText;

    // 事件內容資料
    private string[] eventTitles = { "幸運降臨", "情況加劇", "宇宙射線", "能量補充" };
    private string[] eventDescs = { "目前玩家 加 2 分！", "選擇一張情境卡，消除目前所有步驟卡！", "全體玩家 扣 1 分！", "全體玩家 加 1 分！" };

    public void ShowRandomEvent()
    {
        if (situationPanel != null)
        {
            int randomIndex = Random.Range(0, eventTitles.Length);
            situationTitleText.text = eventTitles[randomIndex];
            situationDescriptionText.text = eventDescs[randomIndex];

            situationPanel.SetActive(true);

            // 執行實際的分數變動
            ApplyEventEffect(randomIndex);
        }
    }

    private void ApplyEventEffect(int eventID)
    {
        GameFlowManager flow = FindObjectOfType<GameFlowManager>();
        if (flow == null) return;

        switch (eventID)
        {
            case 0: // 幸運降臨
                flow.AddScoreToSelectedPlayer(2);
                break;
            case 2: // 宇宙射線
                flow.AddScoreToSelectedPlayer(-1);
                break;
            case 3: // 能量補充
                flow.AddScoreToSelectedPlayer(1);
                break;
        }
    }

    // 當玩家在彈窗按下「確認」
    public void HidePanel()
    {
        if (situationPanel != null)
        {
            situationPanel.SetActive(false);
            // 歸零轉盤並回到遊戲畫面
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowPanel(UIManager.Instance.gamePanel);
            }
        }
    }
}