using Dialogue_System.Nodes;
using Dialogue_System.Nodes.Input;
using Dialogue_System.Nodes.Input.Basic;
using Dialogue_System.Nodes.Math;
using UnityEngine;

namespace DialogueSystem.Nodes.Logic
{
    public abstract class LogicNode : Node
    {
        protected override void OnStart() { }
        protected override void OnStop() { }

        protected override void OnUpdate()
        {
            SetSuccess();
        }

        public virtual bool GetLogicValue()
        {
            return false;
        }
        
        public static float GetFloatNodeValue(Node node)
        {
            if (node == null) return 0;
            
            return node switch
            {
                ConstantNode cNode => cNode.ReturnValue<float>(),
                FloatNode fNode => fNode.ReturnValue<float>(),
                IntNode iNode => iNode.ReturnValue<float>(),
                TimeNode tNode => tNode.ReturnValue<float>(),
                RandomNode rNode => rNode.ReturnValue<float>(),
                MathNode rNode => rNode.ReturnValue(),
                _ => 0
            };
        }  
        

        public static bool GetBoolNodeValue(SingleConnection input)
        {
            if (input.node == null) return false;

            return input.node switch
            {
                BooleanNode booleanNode => booleanNode.ReturnValue<bool>(),
                LogicNode logicNode => GetLocicNodeValue(logicNode),
                _ => false
            };
        }
        
        public static Vector4 GetVectorNodeValue(ValueNode node)
        {
            if (node == null) return Vector4.zero;
            
            return node switch
            {
                Vector2Node vector2Node => vector2Node.ReturnValue<Vector2>(),
                Vector3Node vector3Node => vector3Node.ReturnValue<Vector3>(),
                Vector4Node vector4Node => vector4Node.ReturnValue<Vector4>(),
                _ => Vector4.zero
            };
        }
        
        public static bool GetLocicNodeValue(LogicNode logicNode)
        {
            if (logicNode == null) return false;
            
            return logicNode.GetLogicValue();
        }

        protected override void CloneNode(Node node)
        {
            
        }
    }
}