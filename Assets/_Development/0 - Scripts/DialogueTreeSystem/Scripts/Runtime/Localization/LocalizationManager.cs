using System.Collections.Generic;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance => _instance;
    private static LocalizationManager _instance;

    public GameLanguage gameLanguage;

    [Space]
    public List<TextAsset> localizations = new();
    
    public delegate void LanguageChangedHandler();
    public event LanguageChangedHandler OnLanguageChanged;

    private void Awake()
    {
        _instance = this;
        LocalizationSystem.Init(localizations);
    }

    public bool ChangeLanguage(GameLanguages language)
    {
        if (gameLanguage.language == language) return false;
        
        gameLanguage.language = language;
        OnLanguageChanged?.Invoke();
        
        return true;
    }

    public DialogueLine GetLocalisedLine(string key)
    {
        return LocalizationSystem.GetLocalisedValue(key);
    }
}