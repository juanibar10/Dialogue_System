using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using Unity.EditorCoroutines.Editor;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class SubdialogueNodeView : BidirectionNodeView
    {
        private DropdownField _dialogueField;
        private Button _openDialogueButton;
        
        private List<DialogueContainer> _containers;

        public SubdialogueNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Subdialogue Node";
            
            GeneratePorts();
            nodeType = NodeType.Flow;
            
            if (node == null) return;
            
            var n = node as SubdialogueNode;
            if (n == null) return;
            
            _dialogueField = new DropdownField
            {
                choices = GetChoices()
            };
            
            _dialogueField.RegisterValueChangedCallback(evt =>
            {
                n.subdialogue = _containers.FirstOrDefault(container => container.name == evt.newValue);
            });
            
            _dialogueField.SetValueWithoutNotify(n.subdialogue != null ? n.subdialogue.name : "None");

            _openDialogueButton = new Button(OpenSubdialogue)
            {
                text = "Open Subdialogue",
                style =
                {
                    display = _dialogueField.value != "None" ? DisplayStyle.Flex : DisplayStyle.None
                }
            };

            mainContainer.Add(_openDialogueButton);
            mainContainer.Add(_dialogueField);

            EditorCoroutineUtility.StartCoroutine(ChoicesCheck(), this);
        }

        private void OpenSubdialogue()
        {
            var window = DialogueSystemWindow.instance;
            Debug.Log(window);
            if (window == null) return;
            
            if (node == null) return;
            var n = node as SubdialogueNode;
            
            if (n == null) return;
            if (n.subdialogue == null) return;

            window.OpenSubDialogue(n.subdialogue);
        }

        private IEnumerator ChoicesCheck()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(0.5f);
                _dialogueField.choices = GetChoices();

                if (node == null) continue;
                
                var n = node as SubdialogueNode;
                _dialogueField.SetValueWithoutNotify(n.subdialogue != null ? n.subdialogue.name : "None");
                _openDialogueButton.style.display = _dialogueField.value != "None" ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
        
        private List<string> GetChoices()
        {
            _containers = AssetDatabase.FindAssets("t:DialogueContainer")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<DialogueContainer>)
                .ToList();
            
            var dialogueDatabases = AssetDatabase.FindAssets("t:DialogueDatabase")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<DialogueDatabase>)
                .ToList();

            foreach (var database in dialogueDatabases)
            {
                _containers.AddRange(database.dialogues);
            }

            var window = DialogueSystemWindow.instance;
            
            if(window != null)
            {
                var editorStack = window.dialogueStack;

                foreach (var eDialogueContainer in editorStack)
                {
                    if (_containers.Contains(eDialogueContainer))
                        _containers.Remove(eDialogueContainer);
                }
            }

            if (node == null) return _containers.Select(container => container.name).ToList();
            
            _containers.Remove(node.container);
            var n = node as SubdialogueNode;
            
            _containers.Remove(n.subdialogue);

            var list = _containers.Select(container => container.name).ToList();
            list.Insert(0, "None");
            
            return list;
        }

        protected override void GeneratePorts()
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(Flow));
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Flow));
        }
        
        protected override void OnValuesChanged()
        {
            if (node == null) return;
            var n = node as SubdialogueNode;
            
            if (n == null) return;
            
            _dialogueField.value = n.subdialogue.name;
            _openDialogueButton.style.display = n.container ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}