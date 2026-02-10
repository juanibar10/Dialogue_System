using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

#if UNITY_EDITOR
using UnityEditor;
#endif

public enum GameLanguages
{
    En = 0,
    Es = 1,
    Ca = 2,
    De = 3,
    Eu = 4,
    Fr = 5,
    Hi = 6,
    It = 7,
    Ja = 8,
    Ko = 9,
    Pt = 10,
    Zh = 11
}

#if UNITY_EDITOR
[InitializeOnLoad]
#endif
public static class LocalizationSystem
{
    public static bool _isInitialized;
    public static GameLanguages _language => GetLanguageScriptable().language;
    public static List<Dictionary<string, DialogueLine>> _localisedLanguages;
    
    private const char LineSeparator = '\n';
    private const char FieldSeparator = '\t';

    private const string FolderPath = "Assets/_Development/0 - Scripts/DialogueTreeSystem/Localization/Files/";

    static LocalizationSystem()
    {
#if UNITY_EDITOR
        Init();
#endif
    }
    
    public static void Init(List<TextAsset> localizationFiles = null, bool bypassInitialization = false)
    {
        if (_isInitialized && !bypassInitialization) return;

        _localisedLanguages = new List<Dictionary<string, DialogueLine>>();

        var csvFiles = localizationFiles;
        if (csvFiles == null)
        {
#if UNITY_EDITOR
            csvFiles = GetLocalizationFilesEditor();
#endif
        }

        if (csvFiles == null) return;
        
        for (var i = 0; i < Enum.GetNames(typeof(GameLanguages)).Length; i++)
        {
            var dictionary = GetDictionaryValues(csvFiles, i);
            _localisedLanguages.Add(dictionary);
        }
        
        _isInitialized = true;
    }

#if UNITY_EDITOR
    private static List<TextAsset> GetLocalizationFilesEditor()
    {
        var localizationFiles = new List<TextAsset>();

        var guids = AssetDatabase.FindAssets("t:TextAsset", new[] { FolderPath });

        foreach (var guid in guids)
        {
            var assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var localizationFile = AssetDatabase.LoadAssetAtPath<TextAsset>(assetPath);

            if (localizationFile == null) continue;
            localizationFiles.Add(localizationFile);
        }

        return localizationFiles;
    }
#endif
    
    public static GameLanguage GetLanguageScriptable()
    {
        var languageScriptable = Resources.Load<GameLanguage>("GameLanguage");
        return languageScriptable != null ? languageScriptable : null;
    }
    
    public static DialogueLine GetLocalisedValue(string key)
    {
        if ((int)_language < 0 || (int)_language >= _localisedLanguages.Count)
        {
            Debug.LogError("Language index is out of range.");
            return null;
        }

        var languageDict = _localisedLanguages[(int)_language];
        if (languageDict.TryGetValue(key, out var value))
        {
            return value;
        }

        Debug.LogWarning($"Localization key '{key}' not found. Returning null.");
        return null;
    }
    public static List<string> GetKeys()
    {
        if (!_isInitialized) Init();
        return _localisedLanguages[(int)_language].Keys.ToList();
    }

    private static Dictionary<string, DialogueLine> GetDictionaryValues(List<TextAsset> csvFiles, int attributeId)
    {
        var dictionary = new Dictionary<string, DialogueLine>();

        foreach (var csvFile in csvFiles)
        {
            if (csvFile == null)
            {
                Debug.LogError("CSV file is null.");
                continue;
            }

            var lines = csvFile.text.Split(new[] { LineSeparator }, StringSplitOptions.RemoveEmptyEntries);
            var attributeIndex = attributeId + 3;

            foreach (var line in lines.Skip(1))
            {
                var fields = line.Split(FieldSeparator);
                if (fields.Length <= attributeIndex) continue;

                var key = fields[0];
                if (!int.TryParse(fields[1], out var character) || !float.TryParse(fields[2], out var duration)) continue;

                var dialogueLine = new DialogueLine
                {
                    Character = character,
                    Duration = duration,
                    Line = fields[attributeIndex],
                    lineKey =  key,
                };
                
                dictionary[key] = dialogueLine;
            }
        }

        return dictionary;
    }
    public static async Task PreloadDialogueAudio(string key)
    {
        if (_localisedLanguages[(int)_language].TryGetValue(key, out var dialogueLine))
        {
            await dialogueLine.LoadAudioClipAsync();
        }
    }

#if UNITY_EDITOR
    [MenuItem("Tools/Init Localization")]
    public static void EditorInit()
    {
        Init(null, true);
    }
#endif
}

[Serializable]
public class DialogueLine
{
    public int Character = -1;
    public float Duration = 0f;
    
    public string Line = "";
    public string lineKey = "";
    
    private AudioClip _clip;
    public AudioClip Clip => _clip;

    public async Task LoadAudioClipAsync()
    {
        var languageName = LocalizationSystem._language.ToString();
        var key = languageName + "_" + lineKey;
        
        var handle = Addressables.LoadAssetAsync<AudioClip>(key);
        await handle.Task;
        
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            _clip = handle.Result;
            Debug.Log($"Audio clip loaded: {key}");
        }
        else
        {
            Debug.LogError($"Failed to load audio clip: {key}");
            Addressables.Release(handle);
        }
    }
}
