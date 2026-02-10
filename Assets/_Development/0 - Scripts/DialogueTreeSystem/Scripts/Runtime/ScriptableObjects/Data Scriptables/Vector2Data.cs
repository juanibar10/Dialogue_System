using Sirenix.OdinInspector;
using UnityEngine;

namespace DialogueSystem.ScriptableObjects
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Vector2", menuName = "Dialogue System/Data/Vector 2", order = 97)]
    public class Vector2Data : DataScriptable
    {
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
        [OnValueChanged(nameof(OnValueChangedMethod))]
        public Vector2 value;


        public delegate void OnValueChanged(Vector2 newValue);
        public OnValueChanged onValueChanged;

        public void OnValueChangedMethod()
        {
            onValueChanged?.Invoke(value);
        }
    }
}