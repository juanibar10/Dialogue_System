using System;
using DialogueSystem.ScriptableObjects;
using UnityEngine;

namespace Dialogue_System.Nodes.Input.Basic
{
    public class ColorNode : ValueNode
    {
        public Color32 value;
        public ColorData data;
        
        public override T ReturnValue<T>()
        {
            var returnValue = data == null ? value : data.value;
            return (T)Convert.ChangeType(returnValue, typeof(T));
        }

        public override bool IsDefault()
        {
            var returnValue = data == null ? value : data.value;
            
            var defaultColor = Color.black;
            defaultColor.a = 0;
            
            return returnValue == defaultColor;
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as ColorNode;
            if (n == null) return;

            value = n.value;
            data = n.data;
        }
    }
}