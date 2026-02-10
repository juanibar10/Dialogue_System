using Sirenix.OdinInspector;
using UnityEngine;

namespace DialogueSystem.ScriptableObjects
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Color", menuName = "Dialogue System/Data/Color", order = 1)]
    public class ColorData : DataScriptable
    {
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
        public Color32 value;

        public delegate void OnValueChanged(Color32 newValue);
        public OnValueChanged onValueChanged;

        public void SetValue(Color32 newValue)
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