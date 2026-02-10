using Sirenix.OdinInspector;
using UnityEngine;

namespace DialogueSystem.ScriptableObjects
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Vector3", menuName = "Dialogue System/Data/Vector 3", order = 98)]
    public class Vector3Data : DataScriptable
    {
        [HorizontalGroup("Data"), HideLabel]
        [BoxGroup("Data/Value", CenterLabel = true)]
        [OnValueChanged(nameof(OnValueChangedMethod))]
        public Vector3 value;


        public delegate void OnValueChanged(Vector3 newValue);
        public OnValueChanged onValueChanged;

        public void OnValueChangedMethod()
        {
            onValueChanged?.Invoke(value);
        }
    }
}