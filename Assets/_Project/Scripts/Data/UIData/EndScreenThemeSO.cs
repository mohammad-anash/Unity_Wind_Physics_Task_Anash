using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewEndScreenTheme", menuName = "UI/End Screen Theme")]
public class EndScreenThemeSO : ScriptableObject
{
    [Header("Content")]
    [SerializeField] private string _titleText = "MISSION COMPLETE";
    [SerializeField] private string _buttonText = "PLAY AGAIN";

    [Header("Theme Colors")]
    [SerializeField] private Color _titleColor = Color.white;
    [SerializeField] private ColorBlock _buttonColors = ColorBlock.defaultColorBlock;

    [Header("2D Audio")]
    [SerializeField] private SoundSO _themeSound;

    // --- Public Read-Only Properties ----------------
    public string TitleText => _titleText;
    public string ButtonText => _buttonText;
    public Color TitleColor => _titleColor;
    public ColorBlock ButtonColors => _buttonColors;
    public SoundSO ThemeSound => _themeSound;
}
