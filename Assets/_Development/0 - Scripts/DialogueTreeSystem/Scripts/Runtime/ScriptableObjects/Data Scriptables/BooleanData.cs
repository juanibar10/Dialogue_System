using DialogueSystem.ScriptableObjects;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue_System
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Bool", menuName = "Dialogue System/Data/Bool", order = 0)]
    public class BooleanData : DataScriptable
    {
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
        public bool value;
        
        public delegate void OnValueChanged(bool newValue);
        public OnValueChanged onValueChanged;

        public void SetValue(bool newValue)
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