using UnityEngine;

namespace DialogueTreeSystem.Localization
{
    public class LanguageChanger : MonoBehaviour
    {
        public GameLanguages language;
    
        private LocalizationManager _manager;

        private void Start()
        {
            _manager = LocalizationManager.Instance;
        }

        public void ChangeLanguage()
        {
            _manager.ChangeLanguage(language);
        }
    }
}
