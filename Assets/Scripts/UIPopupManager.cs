using UnityEngine;
using TMPro;

public class UIPopupManager : MonoBehaviour
{
    public GameObject situationPanel;
    public TextMeshProUGUI situationTitleText;
    public TextMeshProUGUI situationDescriptionText;

    // 事件內容資料
    private string[] eventTitles = { "情況加劇", "奇蹟", "獨樂樂不如眾樂樂", "小補償" };
    private string[] eventDescs = { "選擇一張情境卡，消除目前所有步驟卡！", "直接畫得依張情境卡(無視條件)", "抽兩張放情境卡下", "補排至四張" };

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
        // 現在的事件是「玩家手動操作實體卡片」，

        switch (eventID)
        {
            case 0: // 情況加劇
                Debug.Log("事件：消除所有步驟卡");
                break;
            case 1: // 奇蹟
                Debug.Log("事件：無視條件獲得情境卡");
                break;
            case 2: // 獨樂樂不如眾樂樂
                Debug.Log("事件：抽兩張放情境卡下");
                break;
            case 3: // 小補償
                Debug.Log("事件：補排至四張");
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