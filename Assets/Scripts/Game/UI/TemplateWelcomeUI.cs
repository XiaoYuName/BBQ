using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XFramework;

/// <summary>可删除的模板示例。业务界面应独立继承 UIBase。</summary>
public sealed class TemplateWelcomeUI : UIBase
{
    [SerializeField] private TMP_Text statusLabel;
    [SerializeField] private Button exampleButton;
    private int clickCount;
    private GameManager manager;
    private void Start() { Init(); Open(); }

    public override void Init()
    {
        manager = GameManager.Instance;
        exampleButton.onClick.RemoveListener(OnExampleClicked);
        exampleButton.onClick.AddListener(OnExampleClicked);
        if (manager != null)
        {
            manager.Ready -= OnReady;
            manager.Ready += OnReady;
            if (manager.IsReady) OnReady();
            else { statusLabel.text = "Initializing framework..."; exampleButton.interactable = false; }
        }
    }

    private void OnReady()
    {
        statusLabel.text = "Framework ready. Start building your game.";
        exampleButton.interactable = true;
    }

    private void OnExampleClicked()
    {
        clickCount++;
        statusLabel.text = $"UI input works · Clicks: {clickCount}";
        LuaManager.Instance?.Publish("template.click", clickCount);
    }

    protected override void OnDestroy()
    {
        if (manager != null) manager.Ready -= OnReady;
        if (exampleButton != null) exampleButton.onClick.RemoveListener(OnExampleClicked);
        base.OnDestroy();
    }
}
