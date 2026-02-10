using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue_System
{
    [HideMonoScript]
    public class DialogueSettings : ScriptableObject
    {
        [Title("Settings")]
        public Color color = Color.green;
    }
}