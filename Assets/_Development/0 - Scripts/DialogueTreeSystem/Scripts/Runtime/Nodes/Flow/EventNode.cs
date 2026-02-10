using System.Collections;
using Dialogue_System.Nodes.Input.Basic;
using Dialogue_System.Nodes.Input;
using Dialogue_System.Nodes.Math;
using DialogueSystem.Nodes.Logic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue_System.Nodes
{
    public class EventNode : Node
    {
        public float eventTime = 1;
        public float delayTime;
        
        public DialogueEvent dialogueEvent;
        
        private float _startTime;
        [SerializeField, ReadOnly]private float _duration;
            
        protected override void OnStart()
        {
            _startTime = Time.time;
            var eventInput = GetConnection(PortDirection.Input, typeof(DialogueEvent))[0] as SingleConnection;

            if (eventInput.node != null)
            {
                var node = eventInput.node as EventValueNode;
                container.manager.StartCoroutine(DelayEvent(node.ReturnValue<DialogueEvent>(), delayTime));
            }
            else
            {
                if (dialogueEvent != null)
                    container.manager.StartCoroutine(DelayEvent(dialogueEvent, delayTime));
            }
            
            var timeInput = GetConnection(PortDirection.Input, typeof(float))[0] as SingleConnection;

            if (timeInput.node != null)
            {
                _duration = timeInput.node switch
                {
                    ValueNode valueNode => valueNode.ReturnValue<float>(),
                    RandomNode randomNode => randomNode.ReturnValue<float>(),
                    MathNode mathNode => mathNode.ReturnValue(),
                    _ => _duration
                };
            }
            else
            {
                _duration = eventTime;
            }
        }

        protected override void OnUpdate()
        {
            //Debug.Log((Time.time - _startTime > _duration) + "\nTime => " + (Time.time - _startTime) + "\nDuration => " + _duration);

            if (Time.time - _startTime < _duration) return;
                
            SetSuccess();
        }

        public override Node GetCorrectOutput()
        {
            var output = GetConnection(PortDirection.Output, typeof(Flow))[0] as SingleConnection;
            return output.node;
        }

        private IEnumerator DelayEvent(DialogueEvent dEvent, float time)
        {
            yield return new WaitForSecondsRealtime(time);
            if (dEvent != null) dEvent.Invoke();
        }
        
        protected override void OnStop() { }
        
        protected override void CloneNode(Node node)
        {
            var n = node as EventNode;
            if (n == null) return;

            eventTime = n.eventTime;
            delayTime = n.delayTime;
            dialogueEvent = n.dialogueEvent;
        }
    }
}