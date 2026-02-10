using DialogueSystem.Runtime.ScriptableObjects;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DialogueSystem.ScriptableObjects
{
    [HideMonoScript]
    public abstract class DataScriptable : DialogueScriptable
    {
        [HideInTables]
        [HideInInlineEditors]
        [ReadOnly] public int ID;
        
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Name", CenterLabel = true)]
#if UNITY_EDITOR
        [OnValueChanged(nameof(Select))]
#endif
        public string Name;
        
#if UNITY_EDITOR
        public void Select()
        {
            //name = Name;
            Selection.activeObject = this;
        }
#endif
    }
}