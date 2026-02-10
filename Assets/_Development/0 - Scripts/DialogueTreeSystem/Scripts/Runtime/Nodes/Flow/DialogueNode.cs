using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System.Nodes.Input.Basic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue_System.Nodes
{
    public class DialogueNode : Node
    {
        [TextArea(3, 10)]
        public string key;
        [ReadOnly] public string line;
        
        [Space]
        public Character character;
        public bool isBark;
        
        private string _dialogueLine;

        
        private Character _character;
        
        private float _startTime;

        [ShowInInspector, ReadOnly] private float _duration;

        [SerializeField] private List<DialogueNode> choices = new();
        private bool _canContinue;
        [SerializeField, ReadOnly]private bool lineRead;
        private bool _choicesGenerated;
        private IEnumerator _waitForResponseCo;

        [ReadOnly] public bool isChoice;
        private Node _outputNode;

        private PlayerInput _input;
        
        
        protected override void CloneNode(Node node)
        {
            var n = node as DialogueNode;
            if (n == null) return;

            key = n.key;
            character = n.character;
            isBark = n.isBark;
        }
        
        [Button]
        public void GetTime()
        {
            Debug.Log(GetReadingTime(GetCorrectLine()));
        }
        
        protected override void OnStart()
        {
            _waitForResponseCo = null;
            if (isChoice) return;

            _outputNode = null;
            choices = new List<DialogueNode>();
            
            GetCorrectCharacter();
            GetCorrectLine();
            
            choices = GetPlayerChoices();
            
            _canContinue = false;
            _choicesGenerated = false;
            lineRead = false;

            _input = Player.instance.PlayerInput;
            _input.Dialogues.Continue.performed += _ => ToggleContinue();

            _startTime = 0;
            ShowDialogueLine();
        }

        private void ToggleContinue()
        {
            if (lineRead) return;
            
            TriggerLineEnd();
            
            lineRead = true;
            _startTime = Time.time;
            
            var npc = container.manager.GetCorrectNPC(_character);
            npc.HideLine(isBark);
        }

        protected override void OnUpdate()
        {
            if (!TimeCompleted()) return;
            
            if (isChoice)
            {
                SetSuccess();
                return;
            }
            
            if (state == DState.Failure) return;

            if (!lineRead) return;

            if (choices.Count < 1)
            {
                SetSuccess();
                return;
            }

            if (!_choicesGenerated && choices.Count > 0)
            {
                if (choices.Count == 1)
                {
                    CanContinue();
                    _outputNode = GetCorrectOutput();
                }
                else
                {
                    GenerateChoices();
                    _choicesGenerated = true;
                }
            }

            if (_canContinue)
            {
                SetSuccess();
                return;
            }
            
            state = DState.Running;
        }

        public void TriggerLineEnd()
        {
            DialogueSystemManager.Instance.onLineEnd.Invoke();
        }
        
        protected override void OnStop()
        {
        }

        private bool TimeCompleted()
        {
            return Time.time - _startTime > 0.18f;
        }
        
        private void GenerateChoices()
        {
            var i = 0;
            var isFirst = true;
            foreach (var choice in choices)
            {
                if (choice == null)
                {
                    i++;
                    continue;
                }
                
                choice.isChoice = true;
                var c = choice.GetCorrectCharacter();
                var l = choice.GetCorrectLine();
                
                var npc = container.manager.GetCorrectNPC(c);
                npc.FadeInChoices();
                
                var manager = container.manager.GenerateChoice(c, l, i, ChoiceSelected, isFirst);
                
                if (isFirst)
                {
                    _waitForResponseCo = WaitForResponse(npc.answerTime, manager);
                    container.manager.StartCoroutine(_waitForResponseCo);
                    npc.StartTimer();
                    
                   isFirst = false;
                }

                i++;
            }
        }

        private IEnumerator WaitForResponse(float responseTime, ChoicesManager choicesManager)
        {
            yield return new WaitForSeconds(responseTime);
            
            if(_canContinue) yield break;
            ChoiceSelected(choicesManager);
        }

        public void ChoiceSelected(ChoicesManager choicesManager)
        {
            foreach (var choice in choices)
            {
                if (choice == null) continue;
                
                var c = choice.GetCorrectCharacter();
                var npc = container.manager.GetCorrectNPC(c);
                
                if (npc == null) continue;
                npc.ClearChoices();
            }

            if (GetConnection(PortDirection.Output, typeof(Flow))[0] is not MultiConnection outputs ||
                outputs.connections.Count <= 0) return;

            _outputNode = outputs.connections[choicesManager.index].node;

            CanContinue();
            
        }

        private void CanContinue()
        {
            _canContinue = true;
        }

        public Character GetCorrectCharacter()
        {
            var characterInput = GetConnection(PortDirection.Input, typeof(Character))[0] as SingleConnection;
            if (characterInput?.node != null)
            {
                var n = characterInput.node as CharacterNode;
                _character = n != null ? n.ReturnValue<Character>() : null;
            }
            else
            {
                _character = character;
            }

            return _character;
        }

        private string GetCorrectLine()
        {
            var dialogueInput = GetConnection(PortDirection.Input,typeof(string))[0] as SingleConnection;
            
            if (dialogueInput?.node != null)
            {
                var n = dialogueInput.node as StringNode;
                _dialogueLine = n != null ? n.ReturnValue<string>() : null;
            }
            else
            {
                _dialogueLine = line;
            }

            return _dialogueLine;
        }

        private List<DialogueNode> GetPlayerChoices()
        {
            var playerChoices = new List<DialogueNode>();

            if (GetConnection(PortDirection.Output, typeof(Flow))[0] is not MultiConnection outputs ||
                outputs.connections.Count <= 0) return playerChoices;

            playerChoices.AddRange(outputs.connections.Where(output => output.node != null)
                .Select(_ => (DialogueNode)null));

            var i = 0;
            foreach (var output in outputs.connections.Where(output => output.node != null))
            {
                if (output.node is DialogueNode dialogueNode)
                {
                    playerChoices[i] = dialogueNode;
                }
                else playerChoices[i] = RecursiveDialogueFinder(output.node);

                i++;
            }

            var notNullCount = playerChoices.Count(choice => choice != null);
            if (notNullCount <= 1)
            {
                playerChoices = playerChoices.Where(choice => choice != null).ToList();
            }

            return playerChoices;
        }

        private DialogueNode RecursiveDialogueFinder(Node node)
        {
            while (true)
            {
                if (node == null) return null;

                if (node is DialogueNode dNode) return dNode;

                var outNode = node.GetCorrectOutput();
                if (outNode == null) return null;

                if (outNode is DialogueNode dialogueNode) return dialogueNode;

                node = outNode;
            }
        }

        private void ShowDialogueLine()
        {
            var isValid = container.manager.ShowDialogueLine(_character, _dialogueLine, _duration, isBark);

            if (!isValid) state = DState.Failure;
        }
        
        public override Node GetCorrectOutput()
        {
            if (_outputNode != null) return _outputNode;
            
            if (GetConnection(PortDirection.Output, typeof(Flow))[0] is not MultiConnection outputs ||
                outputs.connections.Count <= 0) return null;

            foreach (var connection in outputs.connections)
            {
                if (connection.node == null) continue;
                return connection.node;
            }

            return null;
        }

        private static float GetReadingTime(string content)
        {
            var wordCount = content.Split(new[] {' '},StringSplitOptions.RemoveEmptyEntries).Length;

            var time =  wordCount / 180f * 60f;

            if (time < 2) time = 2;

            return time;
        }
    }
}