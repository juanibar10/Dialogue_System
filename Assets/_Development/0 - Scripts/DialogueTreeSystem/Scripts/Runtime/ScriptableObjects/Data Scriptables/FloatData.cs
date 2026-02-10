using DialogueSystem.ScriptableObjects;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue_System
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Float", menuName = "Dialogue System/Data/Float", order = 3)]
    public class FloatData : DataScriptable
    {
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
        public float value;
        
        public delegate void OnValueChanged(float newValue);
        public OnValueChanged onValueChanged;

        public void SetValue(float newValue)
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