using System;
using DialogueSystem.ScriptableObjects;

namespace Dialogue_System.Nodes.Input.Basic
{
    public class IntNode : ValueNode
    {
        public int value;
        public IntData data;
        
        public override T ReturnValue<T>()
        {
            var returnValue = data == null ? value : data.value;
            return (T)Convert.ChangeType(returnValue, typeof(T));
        }
        
        public override bool IsDefault()
        {
            var returnValue = data == null ? value : data.value;
            return returnValue == default;
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as IntNode;
            if (n == null) return;

            value = n.value;
            data = n.data;
        }
    }
}