using System;

namespace Dialogue_System.Nodes.Input.Basic
{
    public class StringNode : ValueNode
    {
        public string value;
        public StringData data;
        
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
            var n = node as StringNode;
            if (n == null) return;

            value = n.value;
            data = n.data;
        }
    }
}