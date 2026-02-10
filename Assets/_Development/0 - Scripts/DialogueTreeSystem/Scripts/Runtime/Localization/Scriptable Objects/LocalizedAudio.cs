using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Localized Audio", menuName = "Dialogue System/Localization/Localized Audio", order = 0)]
public class LocalizedAudio : ScriptableObject
{ 
    public List<AudioClip> audios = new();
}