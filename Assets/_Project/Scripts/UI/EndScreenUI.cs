using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreenUI : MonoBehaviour
{
    [Header("Panel & Elements")]
    [SerializeField] private GameObject _panelRoot;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private Button _restartButton;
    [SerializeField] private TextMeshProUGUI _buttonText;

    [Header("Themes")]
    [SerializeField] private EndScreenThemeSO _winTheme;
    [SerializeField] private EndScreenThemeSO _lossTheme;

    [Header("Audio")]
    [SerializeField] private AudioEventChannelSO _audioChannel;

    private bool HasInvalidSetup =>
        _panelRoot == null || _titleText == null || _restartButton == null ||
        _winTheme == null || _lossTheme == null;

    private void Awake()
    {
        if (HasInvalidSetup)
        {
            Debug.LogWarning("EndScreenUI: Please assign all required references.", this);
            enabled = false;
            return;
        }

        // Hide panel at start & wire up restart button
        _panelRoot.SetActive(false);
        _restartButton.onClick.AddListener(RestartScene);
    }

    private void OnDestroy()
    {
        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveListener(RestartScene);
        }
    }

    public void ShowWin() => Show(_winTheme);

    public void ShowLoss() => Show(_lossTheme);

    private void Show(EndScreenThemeSO theme)
    {
        // 1. Apply visual theme
        _titleText.text = theme.TitleText;
        _titleText.color = theme.TitleColor;
        _restartButton.colors = theme.ButtonColors;

        if (_buttonText != null)
        {
            _buttonText.text = theme.ButtonText;
        }

        // 2. Show panel, pause game simulation & unlock cursor
        _panelRoot.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 3. Play 2D Win/Loss audio if assigned
        if (_audioChannel != null && theme.ThemeSound != null)
        {
            _audioChannel.RaiseEvent(theme.ThemeSound);
        }
    }

    private void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
