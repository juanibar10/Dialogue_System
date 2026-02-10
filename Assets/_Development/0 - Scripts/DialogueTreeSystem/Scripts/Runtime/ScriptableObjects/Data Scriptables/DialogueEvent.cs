using DialogueSystem.ScriptableObjects;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue_System.Nodes
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Event", menuName = "Dialogue System/Data/Event", order = 2)]
    public class DialogueEvent : DataScriptable
    {
        public delegate void DEvent();
        public event DEvent dEvent;
        
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
#if UNITY_EDITOR
        [OnValueChanged(nameof(Select))]
#endif
        [TextArea(3,5)]
        public string Description;
        
        public void Invoke()
        {
            dEvent?.Invoke();
        }
    }
}