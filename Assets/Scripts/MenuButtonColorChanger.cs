using UnityEngine;
using UnityEngine.UI;

public class MenuButtonColorChanger : MonoBehaviour
{
    [Header("Кнопки меню")]
    public Button[] menuButtons;
    public Dropdown[] dropdowns;
    public Slider[] sliders;

    [Header("Предзаданные темы")]
    public ButtonColorTheme[] themes = new ButtonColorTheme[3];

    [Header("Dropdown выбора темы")]
    public Dropdown themeDropdown;

    private void Awake()
    {
        if (menuButtons == null || menuButtons.Length == 0)
        {
            menuButtons = GetComponentsInChildren<Button>(true);
        }

        if (sliders == null || sliders.Length == 0)
        {
            sliders = GetComponentsInChildren<Slider>(true);
        }

        if (dropdowns == null || dropdowns.Length == 0)
        {
            dropdowns = GetComponentsInChildren<Dropdown>(true);
        }

        if (themeDropdown != null)
        {
            themeDropdown.onValueChanged.AddListener(ApplyTheme);
            ApplyTheme(themeDropdown.value);
        }
        else
        {
            Debug.LogWarning("MenuButtonColorChanger: themeDropdown не назначен");
        }
    }

    private void OnDestroy()
    {
        if (themeDropdown != null)
        {
            themeDropdown.onValueChanged.RemoveListener(ApplyTheme);
        }
    }

    public void ApplyTheme(int themeIndex)
    {
        if (themes == null || themeIndex < 0 || themeIndex >= themes.Length)
        {
            Debug.LogWarning($"MenuButtonColorChanger: неверный индекс темы {themeIndex}");
            return;
        }

        ButtonColorTheme theme = themes[themeIndex];
        if (theme == null) return;

        ColorBlock block = BuildColorBlock(theme);

        // --- Кнопки ---
        foreach (Button button in menuButtons)
        {
            if (button == null) continue;
            button.colors = block;
        }

        // --- Dropdown ---
        foreach (Dropdown dropdown in dropdowns)
        {
            if (dropdown == null) continue;
            dropdown.colors = block;     
        }

        // --- Slider ---
        foreach (Slider slider in sliders)
        {
            if (slider == null) continue;
            slider.colors = block;    
        }
    }

    private ColorBlock BuildColorBlock(ButtonColorTheme theme)
    {
        ColorBlock block = ColorBlock.defaultColorBlock;
        block.normalColor = theme.normalColor;
        block.highlightedColor = theme.highlightedColor;
        block.pressedColor = theme.pressedColor;
        block.selectedColor = theme.selectedColor;
        return block;
    }
}