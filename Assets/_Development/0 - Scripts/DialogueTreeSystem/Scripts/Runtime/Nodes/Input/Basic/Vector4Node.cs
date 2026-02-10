using System;
using DialogueSystem.ScriptableObjects;
using UnityEngine;

namespace Dialogue_System.Nodes.Input.Basic
{
    public class Vector4Node : ValueNode
    {
        public Vector4 value;
        public Vector4Data data;
        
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
            var n = node as Vector4Node;
            if (n == null) return;

            value = n.value;
            data = n.data;
        }
    }
}