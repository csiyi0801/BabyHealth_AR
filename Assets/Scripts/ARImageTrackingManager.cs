using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARImageTrackingManager : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;

    [Header("Settings")]
    public GameObject animationPanel; // 掃描成功後要跳轉的 Panel (aranimationPanel)
    public int scanScoreReward = 5;   // 掃描成功的基本獎勵分數

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        // 註冊掃描事件
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        // 取消註冊
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    // 當 AR 鏡頭偵測到圖片變化時觸發
    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            // 只要掃描到任何在庫中的卡牌
            OnImageRecognized(trackedImage.referenceImage.name);
        }
    }

    private void OnImageRecognized(string imageName)
    {
        Debug.Log($"成功掃描到卡牌: {imageName}");

        // 取得 GameFlowManager 並幫目前選中的玩家加分
        GameFlowManager flow = FindObjectOfType<GameFlowManager>();
        if (flow != null)
        {
            // 呼叫你 GameFlowManager 裡的加分方法
            flow.AddScoreToSelectedPlayer(scanScoreReward);
        }

        // 透過 UIManager 切換畫面，開啟動畫畫面
        if (UIManager.Instance != null && animationPanel != null)
        {
            UIManager.Instance.ShowPanel(animationPanel);
        }
        else
        {
            Debug.LogError("無法跳轉畫面：UIManager 或 animationPanel 遺失！");
        }
    }
}