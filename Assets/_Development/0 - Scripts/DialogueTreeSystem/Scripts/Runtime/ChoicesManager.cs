using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dialogue_System
{
    public class ChoicesManager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public TMP_Text choiceText;
        public Button choiceButton;

        [Space]
        public Image hoverPanel;
        public Color textOffHover;
        public Color textOnHover;

        private Action<ChoicesManager> _onChoiceSelected;
        [HideInInspector] public int index;
        [HideInInspector] public bool isFirst;

        private Tween _timeTween;
        
        public void TriggerEvent()
        {
            _onChoiceSelected?.Invoke(this);
        }

        public ChoicesManager Initialize(string line, int i, Action<ChoicesManager> action, bool first)
        {
            choiceText.text = line;
            index = i;
            isFirst = first;
            
            _onChoiceSelected += action;

            return this;
        }

        private void OnStartHover()
        {
            _timeTween.Complete();
            _timeTween = hoverPanel.DOFade(1, 0.5f);
            choiceText.DOColor(textOnHover, 0.5f);
        }

        private void OnStopHover()
        {
            _timeTween.Complete();
            _timeTween = hoverPanel.DOFade(0, 0.25f);
            choiceText.DOColor(textOffHover, 0.25f);
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            _timeTween.Complete();
            OnStartHover();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _timeTween.Complete();
            OnStopHover();
        }
    }
}