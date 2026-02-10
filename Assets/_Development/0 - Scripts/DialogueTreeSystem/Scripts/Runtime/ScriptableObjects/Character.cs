using DialogueSystem.Runtime.ScriptableObjects;
using Sirenix.OdinInspector;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Dialogue_System
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Character", menuName = "Dialogue System/Data/Character", order = -2)]
    public class Character : DialogueScriptable
    {
        [HideInTables]
        [HideInInlineEditors]
        public int ID;
        
#if UNITY_EDITOR
        [OnValueChanged(nameof(Select))]
#endif
        public string Name;
        
#if UNITY_EDITOR
        [OnValueChanged(nameof(Select))]
#endif
        [TextArea(3,5)]
        public string Description;
        
        [HideInTables]
        [PreviewField]
        [HideInInlineEditors]
        public Sprite portrait;
        
        [Space]
        [HideInTables]
        [HideInInlineEditors]
        public bool useCustomColor;
        
        [HideInTables]
        [HideInInlineEditors]
        [ShowIf(nameof(useCustomColor))] public Color customColor;
        
        [Space]
        [HideInTables]
        [HideInInlineEditors]
        public bool isPlayer;

        public void OnValidate()
        {
            Name = ID + "_" + name;
        }
        
#if UNITY_EDITOR
        public void Select()
        {
            //name = Name;
            Selection.activeObject = this;
        }
#endif
    }
}