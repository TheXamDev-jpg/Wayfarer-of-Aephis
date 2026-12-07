using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuEvents : MonoBehaviour
{
    private UIDocument _document;
    private VisualElement _rootMenu;
    private Button _button;
    private Label _saveInfo;
    private Button _resetsaveButton;
    private Button _quitButton;

    [SerializeField] private string _startLevelName;
    
    private void Awake()
    {
        _document = GetComponent<UIDocument>();

        _rootMenu = _document.rootVisualElement.Q("RootMenu");

        _saveInfo = _document.rootVisualElement.Q("SaveInfo") as Label;

        _button = _document.rootVisualElement.Q("StartGameButton") as Button;
        _button.RegisterCallback<ClickEvent>(OnPlayGameClick);

        _resetsaveButton = _document.rootVisualElement.Q("ResetSave") as Button;
        _button.RegisterCallback<ClickEvent>(OnResetSaveClick);

        _quitButton = _document.rootVisualElement.Q("Quit") as Button;
        _quitButton.RegisterCallback<ClickEvent>(OnQuitGameClick);

        RefreshSaveInfo();
    }

    private void OnDisable()
    {
        _button.UnregisterCallback<ClickEvent>(OnPlayGameClick);
    }
    
    private void OnPlayGameClick(ClickEvent evt)
    {
        SceneManager.LoadScene(_startLevelName);
    }

    private void OnResetSaveClick(ClickEvent evt)
    {
        SaveManager.Instance.ResetSave();
    }

    private void OnQuitGameClick(ClickEvent evt)
    {
        Application.Quit();
    }

    private void RefreshSaveInfo()
    {
        if (_saveInfo == null) return;

        _saveInfo.text = $"Ship Components Collected: {GetScore()}";
    }

    private int GetScore()
    {
        return SaveManager.Instance.ActiveSaveData.Score;
    }
}
