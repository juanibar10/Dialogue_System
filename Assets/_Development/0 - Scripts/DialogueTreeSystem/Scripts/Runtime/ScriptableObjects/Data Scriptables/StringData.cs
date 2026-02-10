using DialogueSystem.ScriptableObjects;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue_System
{
    [HideMonoScript][CreateAssetMenu(fileName = "New String", menuName = "Dialogue System/Data/String", order = 5)]
    public class StringData : DataScriptable
    {
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
        public string value;
        
        public delegate void OnValueChanged(string newValue);
        public OnValueChanged onValueChanged;

        public void SetValue(string newValue)
        {
            value = newValue;
            onValueChanged?.Invoke(value);
        }
        
        private void OnValidate()
        {
            onValueChanged?.Invoke(value);
        }
    }
}