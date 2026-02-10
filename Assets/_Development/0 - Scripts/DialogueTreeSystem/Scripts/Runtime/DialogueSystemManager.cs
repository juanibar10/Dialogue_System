using System;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System.Nodes;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace Dialogue_System
{
    public class DialogueSystemManager : SerializedMonoBehaviour
    {
        public static DialogueSystemManager Instance => _instance;
        private static DialogueSystemManager _instance;
        
        private DialogueDatabase _database;

        private DialogueContainer _dialogue;
        [SerializeField] private SerializedDictionary<Node, Tuple<Node, Node>> _activeNodes = new();
        public SerializedDictionary<Node, Tuple<Node, Node>> ActivesNodes => _activeNodes;
        
        public List<DialogueNPC> allNpcs = new();
        private bool _onDialogue;
        private bool _paused;

        [Space]
        public DialogueSystemUI dialogueInterface;
        
        public delegate void OnTriggerDialogue();
        public event OnTriggerDialogue onTriggerDialogue;

        [Title("Events")]
        
        public UnityEvent<List<Character>> onDialogueStart; 
        public UnityEvent onLineEnd; 

        private DialogueTrigger _trigger;

        private void OnEnable()
        {
            _instance = this;
        }

        private void OnDisable()
        {
            allNpcs.Clear();   
        }
        
        public void TogglePause(bool value)
        {
            if (!_onDialogue) return;

            _paused = value;
        }

        private void Update()
        {
            if (!_onDialogue || _paused) return;

            // Update all active nodes
            for (var i = _activeNodes.Count - 1; i >= 0; i--)
            {
                var tuple = _activeNodes.Values.ToList()[i];
                var node = tuple.Item2;

                if (node.state == DState.Running)
                {
                    node.Update();
                }
                else
                {
                    if (node.state == DState.Failure)
                    {
                        Debug.LogError(_dialogue.name + " : " + "failure");
                        StopDialogue();
                        return;
                    }

                    // If there are no more active nodes, stop the dialogue
                    if (_activeNodes.Count == 0) continue;
                    // Otherwise, continue with the remaining nodes
                    ChangeCurrentNode(tuple);
                }
            }
            
            
            if (_activeNodes.Count == 0)
            {
                StopDialogue();
            }
        }

        public bool CheckContainsLine(Node key)
        {
            return _activeNodes.ContainsKey(key);
        }

        private void ChangeCurrentNode(Tuple<Node, Node> tuple)
        {
            var originNode = tuple.Item1;
            var lineNode = tuple.Item2;
            
            var nextNode = lineNode.GetCorrectOutput();
            
            if (nextNode == null)
            {
                _activeNodes.Remove(originNode);
                return;
            }

            _activeNodes[originNode] = new Tuple<Node, Node>(originNode, nextNode);
        }

        public void AddParallelLine(Node node)
        {
            Debug.Log("entra");
            var result = _activeNodes.TryAdd(node, new Tuple<Node, Node>(node, node));
            Debug.LogError(result);
        }
        
        public void StartDialogue(DialogueContainer container, DialogueTrigger dialogueTrigger)
        {
            if (_onDialogue) return;

            onTriggerDialogue?.Invoke();
            _dialogue = container;

            ResetAllNodes();
            
            GetNPCsInOrder(_dialogue);
            
            _activeNodes.Clear();
            _activeNodes.Add(_dialogue.rootNode, new Tuple<Node, Node>(_dialogue.rootNode, _dialogue.rootNode));

            _trigger = dialogueTrigger;
            Player.instance.PlayerInput.Dialogues.Enable();
            Player.instance.PlayerInput.Interaction.Disable();
            
            _onDialogue = true;
        }

        private void StopDialogue()
        {
            if (!_onDialogue) return;
            
            _onDialogue = false;
            _activeNodes.Clear();
            _dialogue = null;
            
            allNpcs.Clear();
            _trigger.StopDialogue();
            Player.instance.PlayerInput.Dialogues.Disable();
            Player.instance.PlayerInput.Interaction.Enable();
        }

        private void ResetAllNodes()
        {
            _dialogue.ResetAllNodes(this); 
        }

        private void GetNPCsInOrder(DialogueContainer container)
        {
            Node currentNode = container.rootNode;
            var npcList = new List<Character>();

            while (currentNode != null)
            {
                var correctOutput = currentNode.GetCorrectOutput();

                if (correctOutput == null) break;

                if (correctOutput is DialogueNode dialogueNode)
                {
                    npcList.Add(dialogueNode.GetCorrectCharacter());
                }

                currentNode = correctOutput;
            }
            
            onDialogueStart.Invoke(npcList);
        }

        public bool ShowDialogueLine(Character c, string dialogueLine, float duration, bool isBark)
        {
            var npc = GetCorrectNPC(c);
            if (npc == null) return false;

            npc.ShowDialogueLine(dialogueLine, isBark);

            return true;
        }

        private DialogueNPC GetNpcFromCharacter(Character character)
        {
            return allNpcs.FirstOrDefault(npc => npc.umbraCharacter == character);
        }


        public DialogueNPC GetCorrectNPC(Character c)
        {
            var npc = GetNpcFromCharacter(c);
            if (npc == null)
            {
                return null;
            }

            foreach (var n in allNpcs)
            {
                if (n.umbraCharacter != c) continue;
                npc = n;
                break;
            }

            return npc;
        }

        public ChoicesManager GenerateChoice(Character c, string line, int i, Action<ChoicesManager> action, bool isFirst)
        {
            var npc = GetCorrectNPC(c);

            if (npc == null) return null;
            
            var choice = Instantiate(npc.choicesManager, npc.choicesParent);
            return choice.Initialize(line,i, action, isFirst);
        }
    }
}