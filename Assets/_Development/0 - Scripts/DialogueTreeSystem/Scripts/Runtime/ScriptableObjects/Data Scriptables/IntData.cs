using Sirenix.OdinInspector;
using UnityEngine;

namespace DialogueSystem.ScriptableObjects
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Int", menuName = "Dialogue System/Data/Int", order = 4)]
    public class IntData : DataScriptable
    {
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
        public int value;

        public delegate void OnValueChanged(int newValue);
        public OnValueChanged onValueChanged;

        public void SetValue(int newValue)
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