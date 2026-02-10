using Sirenix.OdinInspector;
using UnityEngine;

[System.Flags]
public enum CharacterName
{
    None = 0,
    Ludwig = 1,
    VanMirlo = 1 << 1,
    Johan = 1 << 2,
    Jules = 1 << 3,
    Louis = 1 << 4,
    Garret = 1 << 5,
    Danco = 1 << 6,
    All = Ludwig | VanMirlo | Johan | Jules | Louis | Garret | Danco
}

public class UmbraCharacter : MonoBehaviour
{
    [TitleGroup("Identity")] public CharacterName characterName;
}
