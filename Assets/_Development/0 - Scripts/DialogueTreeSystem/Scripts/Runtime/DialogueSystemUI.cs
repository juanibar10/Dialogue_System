using TMPro;
using UnityEngine;

namespace Dialogue_System
{
    public class DialogueSystemUI : MonoBehaviour
    {
        public TMP_Text dialogueText;
        [HideInInspector] public CanvasGroup container;

        private void Awake()
        {
            container = GetComponent<CanvasGroup>();
        }
    }
}