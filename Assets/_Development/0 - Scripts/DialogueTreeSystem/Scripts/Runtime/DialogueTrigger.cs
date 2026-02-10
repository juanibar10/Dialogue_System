using System.Collections.Generic;
using Dialogue_System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueSystemManager dialogueSystemManager;
    
    [OnValueChanged(nameof(GetDialogues))]
    public DialogueDatabase database;
        
    [ValueDropdown(nameof(GetDialogues), AppendNextDrawer = true, DisableGUIInAppendedDrawer =false, DropdownTitle = "Select a Dialogue", IsUniqueList = true, SortDropdownItems = true)]
    public DialogueContainer dialogue;

    
    [Space] public bool oneTimeDialogue;
    [ShowIf(nameof(oneTimeDialogue))] public bool removeInteractable;
    [ShowIf(nameof(oneTimeDialogue))]public UnityEvent onDialogueTriggeredOnce; 
    private bool _triggeredOnce;
    
    [Space, ReadOnly] public bool inDialogue;
    
    [Title("Events")]
    public UnityEvent onStart;
    public UnityEvent onEnd;

    
    private void Awake()
    {
        if (dialogueSystemManager == null) dialogueSystemManager = DialogueSystemManager.Instance;
        _triggeredOnce = false;
    }
    
    public List<DialogueContainer> GetDialogues()
    {
        if (database == null)
        {
            dialogue = null;
            return new List<DialogueContainer>();
        }
            
        if (database.dialogues.Count <= 0)
        {
            dialogue = null;
            return new List<DialogueContainer>();
        }
            
        return database.dialogues;
    }

    [Button]
    public void Trigger()
    {
        if (oneTimeDialogue)
        {
            if(_triggeredOnce) return;
            
            _triggeredOnce = true;
            if (removeInteractable)
            {
                gameObject.layer = 0;
                //Destroy(GetComponent<InteractableNPC>());
            }
        }
        
        dialogueSystemManager.StartDialogue(dialogue, this);
        onStart?.Invoke();
        inDialogue = true;
    }

    public void StopDialogue()
    {
        onEnd?.Invoke();
        inDialogue = false;
    }

    public void DestroyComponent(Object obj)
    {
        Destroy(obj);
    }
}
