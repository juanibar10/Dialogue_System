using DG.Tweening;
using Dialogue_System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class DialogueNPC : MonoBehaviour
{
    [FormerlySerializedAs("character")] public Character umbraCharacter;

    [Title("UI")] 
    public CanvasGroup barkContainer;
    public CanvasGroup dialogueContainer;
    
    [Space] 
    public TMP_Text barkText;
    public TMP_Text dialogueText;

    [Space] 
    public float fadeInTime = 0.25f;
    public float fadeOutTime = 0.15f;

    [Title("Animations")] 
    public Animator anim;
    
    [Title("Choices")] 
    public Image timer;
    public float answerTime;
    public Transform choicesParent;
    public ChoicesManager choicesManager;

    private CanvasGroup _choiceContainerGroup;

    private bool _showingBark;
    private bool _showingDialogue;

    private Tween _dialogueTween;

    [FoldoutGroup("Events")]
    [TitleGroup("Events/Line Events")] public UnityEvent onLineStart;
    [TitleGroup("Events/Line Events")] public UnityEvent onLineEnd;
    
    [TitleGroup("Events/Fade In")] public UnityEvent onFadeInStart;
    [TitleGroup("Events/Fade In")] public UnityEvent onFadeInEnd;
    
    [TitleGroup("Events/Fade Out")] public UnityEvent onFadeOutStart;
    [TitleGroup("Events/Fade Out")] public UnityEvent onFadeOutEnd;
    
    [FoldoutGroup("Test")] public string dialogueTest;
    [FoldoutGroup("Test")] public bool isBarkTest;
    [FoldoutGroup("Test")] public bool stopPreviousTest;

    private DialogueSystemManager _dialogueManager;

    private void Start()
    {
        _dialogueManager = DialogueSystemManager.Instance;
        _dialogueManager.onTriggerDialogue += AddNpcToDialogue;

        SetupTexts();
        StopText();

        if (!umbraCharacter.isPlayer) return;
        
        _choiceContainerGroup = choicesParent.parent.GetComponent<CanvasGroup>();
        _choiceContainerGroup.alpha = 0;
    }

    private void SetupTexts()
    {
        if (barkText == null)
            barkText = _dialogueManager.dialogueInterface.dialogueText;
        if (dialogueText == null) 
            dialogueText = _dialogueManager.dialogueInterface.dialogueText;
        
        if(barkContainer == null)
            barkContainer = _dialogueManager.dialogueInterface.container;
        if (dialogueContainer == null) 
            dialogueContainer = _dialogueManager.dialogueInterface.container;
    }

    private void Update()
    {
        if (umbraCharacter == null) return;
        if (!umbraCharacter.isPlayer) return;
        
        if (!(_choiceContainerGroup.alpha <= 0)) return;
        
        if(timer != null) timer.fillAmount = 1;
    }

    private void OnDestroy()
    {
        if (_dialogueManager != null) _dialogueManager.onTriggerDialogue -= AddNpcToDialogue;
    }

    private void AddNpcToDialogue()
    {
        if (_dialogueManager == null) return;
        if (_dialogueManager.allNpcs.Contains(this)) return;

        _dialogueManager.allNpcs.Add(this);
    }


    public void ShowDialogueLine(string dialogue, bool isBark = false, bool stopPrevious = true)
    {
        if (stopPrevious)
        {
            if (IsShowingText())
            {
                StopText();
            }
        }
        else
        {
            if (IsShowingText()) return;
        }

        onLineStart?.Invoke();
        ShowLine(dialogue, isBark);
    }

    private void ShowLine(string dialogue, bool isBark)
    {
        var text = GetText(isBark);
        var container = GetContainer(isBark);

        container.DOFade(0, 0f);
        text.text = umbraCharacter.name + ": " + dialogue;

        if (isBark) _showingBark = true;
        else _showingDialogue = true;

        onFadeInStart?.Invoke();
        if(anim != null) anim.SetLayerWeight(1, 1);
        _dialogueTween = container.DOFade(1, fadeInTime).OnComplete(() =>
        {
            onFadeInEnd?.Invoke();
        });
    }

    public void HideLine(bool isBark)
    {
        var container = GetContainer(isBark);
        
        onFadeOutStart?.Invoke();
        _dialogueTween = container.DOFade(0, fadeOutTime).OnComplete(() =>
        {
            if (isBark) _showingBark = false;
            else _showingDialogue = false;
                    
            onFadeOutEnd?.Invoke();
            onLineEnd?.Invoke();
            
            if(anim != null) anim.SetLayerWeight(1, 0);
        });
    }



    private void StopText()
    {
        _dialogueTween?.Kill();
        
        barkContainer.DOFade(0, 0f);
        barkText.text = "";
        
        dialogueContainer.DOFade(0, 0f);
        dialogueText.text = "";
        
        _showingBark = false;
        _showingDialogue = false;
        
        ClearChoices();
    }

    public void FadeInChoices()
    {
        _choiceContainerGroup.DOFade(1, 0.25f);
    }

    public void ClearChoices()
    {
        _choiceContainerGroup.DOFade(0, 0.1f).OnComplete(() =>
        {
            var choiceCount = choicesParent.childCount;
            for (var i = choiceCount - 1; i >= 0; i--)
            {
                Destroy(choicesParent.GetChild(i).gameObject);
            }
        });
    }

    private TMP_Text GetText(bool isBark)
    {
        return isBark ? barkText : dialogueText;
    }
    private CanvasGroup GetContainer(bool isBark)
    {
        return isBark ? barkContainer : dialogueContainer;
    }

    private bool IsShowingText()
    {
        return _showingBark || _showingDialogue;
    }

    public void StartTimer()
    {
        if (timer != null) timer.DOFillAmount(0, answerTime);
    }
}
