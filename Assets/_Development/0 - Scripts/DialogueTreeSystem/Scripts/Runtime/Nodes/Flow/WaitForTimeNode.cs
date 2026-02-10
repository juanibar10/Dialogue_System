using Dialogue_System.Nodes.Input;
using Dialogue_System.Nodes.Math;
using DialogueSystem.Nodes.Logic;
using UnityEngine;

namespace Dialogue_System.Nodes
{
    public class WaitForTimeNode : Node
    {
        public float duration = 1;
        private float _startTime;

        private float _duration;

        protected override void OnStart()
        {
            _startTime = Time.time;

            var timeInput = GetConnection(PortDirection.Input, typeof(float))[0] as SingleConnection;
            if (timeInput.node != null)
            {
                _duration = timeInput.node switch
                {
                    ValueNode valueNode => valueNode.ReturnValue<float>(),
                    RandomNode randomNode => randomNode.ReturnValue<float>(),
                    MathNode mathNode => mathNode.ReturnValue(),
                    _ => duration
                };
            }
            else
            {
                _duration = duration;
            }
        }

        protected override void OnStop() { }

        protected override void OnUpdate()
        {
            if (!(Time.time - _startTime > _duration)) return;
            
            SetSuccess();
        }

        public override Node GetCorrectOutput()
        {
            var output = GetConnection(PortDirection.Output, typeof(Flow))[0] as SingleConnection;
            return output.node;
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as WaitForTimeNode;
            if (n == null) return;

            duration = n.duration;
        }
    }
}