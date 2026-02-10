using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class LocalizeText : MonoBehaviour
{
    public string key;
    [SerializeField, ReadOnly] private DialogueLine dialogueLine;

    [Space] 
    public AudioSource source;
    
    private TMP_Text _text;
    private LocalizationManager _localizationManager;
    
    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        _localizationManager = LocalizationManager.Instance;
        if (_localizationManager == null) _localizationManager = FindFirstObjectByType<LocalizationManager>();
        
        _localizationManager.OnLanguageChanged += OnLanguageChange;
        OnLanguageChange();
    }

    private void OnDestroy()
    {
        _localizationManager.OnLanguageChanged -= OnLanguageChange;
    }

    private void OnLanguageChange()
    {
        dialogueLine = _localizationManager.GetLocalisedLine(key);
        
        if (dialogueLine == null)
        {
            return;
        }
        
        _text.text = dialogueLine.Line;

        if(source) PreloadAndPlay(dialogueLine);
    }
    
    private async void PreloadAndPlay(DialogueLine dLine)
    {
        await LocalizationSystem.PreloadDialogueAudio(dLine.lineKey);

        Debug.Log(dLine.Clip);

        if (dLine.Clip != null)
        {
            source.clip = dLine.Clip;
            source.PlayOneShot(dLine.Clip);
        }
    }
}
