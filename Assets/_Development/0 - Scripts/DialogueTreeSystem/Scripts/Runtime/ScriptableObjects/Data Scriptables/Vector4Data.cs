using Sirenix.OdinInspector;
using UnityEngine;

namespace DialogueSystem.ScriptableObjects
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Vector4", menuName = "Dialogue System/Data/Vector 4", order = 99)]
    public class Vector4Data : DataScriptable
    {
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
        [OnValueChanged(nameof(OnValueChangedMethod))]
        public Vector4 value;


        public delegate void OnValueChanged(Vector4 newValue);
        public OnValueChanged onValueChanged;

        public void OnValueChangedMethod()
        {
            onValueChanged?.Invoke(value);
        }
    }
}