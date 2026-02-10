using System;

namespace Dialogue_System.Nodes.Input.Basic
{
    public class EventValueNode : ValueNode
    {
        public DialogueEvent value;
        
        public override T ReturnValue<T>()
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        
        public override bool IsDefault()
        {
            return value == null;
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as EventValueNode;
            if (n == null) return;

            value = n.value;
        }
    }
}