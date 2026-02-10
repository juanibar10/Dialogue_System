using System;
using Dialogue_System.Nodes.Input.Basic;
using Dialogue_System.Nodes.Math;
using DialogueSystem.Nodes.Logic;
using UnityEngine;

namespace Dialogue_System.Nodes
{
    public class ValueChangeNode : Node
    {
        public VariableType type;
        
        protected override void OnStart()
        {
            state = DState.Success;

            switch (type)
            {
                case VariableType.Boolean:
                {
                    SetValue(typeof(bool), n =>
                    {
                        if (n == null || n is not BooleanNode booleanNode) return;
                
                        if (booleanNode.data != null && GetBoolValue(out var value))
                        {
                            booleanNode.data.SetValue(value);
                        }
                    });
                    break;
                }
                case VariableType.Color:
                {
                    SetValue(typeof(Color32), n =>
                    {
                        if (n == null || n is not ColorNode colorNode) return;
                
                        if (colorNode.data != null && GetColorValue(out var value))
                        {
                            colorNode.data.SetValue(value);
                        }
                    });
                    break;
                }
                case VariableType.Number:
                {
                    
                    SetValue(typeof(Color32), n =>
                    {
                        if (n == null) return;
            
                        switch (n)
                        {
                            case FloatNode floatNode:
                            {
                                if (floatNode.data != null && GetNumberValue(out var value))
                                {
                                    floatNode.data.SetValue(value);
                                }
                                break;
                            }
                            case IntNode intNode:
                            {
                                if (intNode.data != null && GetNumberValue(out var value))
                                {
                                    intNode.data.SetValue((int)value);
                                }
                                break;
                            }
                        }
                    });
                    break;
                }
                case VariableType.String:
                {
                    SetValue(typeof(Color32), n =>
                    {
                        if (n == null || n is not StringNode stringNode) return;
                
                        if (stringNode.data != null && GetStringValue(out var value))
                        {
                            stringNode.data.SetValue(value);
                        }
                    });
                    break;
                }
                case VariableType.Vector:
                {
                    SetValue(typeof(Color32), n =>
                    {
                        if (n == null) return;
            
                        switch (n)
                        {
                            case Vector2Node vector2Node:
                            {
                                if (vector2Node.data != null && GetVectorValue(out var value))
                                {
                                    vector2Node.data.value = value;
                                }
                                break;
                            }
                            case Vector3Node vector3Node:
                            {
                                if (vector3Node.data != null && GetVectorValue(out var value))
                                {
                                    vector3Node.data.value = value;
                                }
                                break;
                            }
                            case Vector4Node vector4Node:
                            {
                                if (vector4Node.data != null && GetVectorValue(out var value))
                                {
                                    vector4Node.data.value = value;
                                }
                                break;
                            }
                        }
                    });
                    break;
                }
                default:
                    return;
            }
        }

        private void SetValue<T>(T t, Action<Node> action) where T : Type
        {
            var valueInput = GetConnection(PortDirection.Input, t)[0] as SingleConnection;
            action.Invoke(valueInput.node);
        }

        private bool GetBoolValue(out bool value)
        {
            var conditionInput = GetConnection(PortDirection.Input, typeof(bool))[1] as SingleConnection;
            if (conditionInput.node == null)
            {
                value = false;
                return false;
            }

            switch (conditionInput.node)
            {
                case LogicNode logicNode:
                {
                    value = LogicNode.GetLocicNodeValue(logicNode);
                    return true;
                }
                case BooleanNode booleanNode:
                {
                    value = booleanNode.ReturnValue<bool>();
                    return true;
                }
                case RandomNode randomNode:
                {
                    value = randomNode.ReturnValue<bool>();
                    return true;
                }
                default:
                {
                    value = false;
                    return false;
                }
            }
        }
        
        private bool GetColorValue(out Color32 value)
        {
            var conditionInput = GetConnection(PortDirection.Input, typeof(Color32))[1] as SingleConnection;
            if (conditionInput.node == null)
            {
                value = new Color32();
                return false;
            }

            switch (conditionInput.node)
            {
                case ColorNode colorNode:
                {
                    value = colorNode.ReturnValue<Color32>();
                    return true;
                }
                case RandomNode randomNode:
                {
                    value = randomNode.ReturnValue<Color32>();
                    return true;
                }
                default:
                {
                    value = new Color32();
                    return false;
                }
            }
        }

        private bool GetNumberValue(out float value)
        {
            var conditionInput = GetConnection(PortDirection.Input, typeof(float))[1] as SingleConnection;
            if (conditionInput.node == null)
            {
                value = 0;
                return false;
            }

            switch (conditionInput.node)
            {
                case ConstantNode constantNode:
                {
                    value = constantNode.ReturnValue<float>();
                    return true;
                }
                case FloatNode floatNode:
                {
                    value = floatNode.ReturnValue<float>();
                    return true;
                }
                case IntNode intNode:
                {
                    value = intNode.ReturnValue<int>();
                    return true;
                }
                case TimeNode timeNode:
                {
                    value = timeNode.ReturnValue<float>();
                    return true;
                }
                case RandomNode randomNode:
                {
                    value = randomNode.ReturnValue<float>();
                    return true;
                }
                case MathNode mathNode:
                {
                    value = mathNode.ReturnValue();
                    return true;
                }
                default:
                {
                    value = 0;
                    return false;
                }
            }
        }

        private bool GetStringValue(out string value)
        {
            var conditionInput = GetConnection(PortDirection.Input, typeof(string))[1] as SingleConnection;
            if (conditionInput.node == null)
            {
                value = "";
                return false;
            }


            if (conditionInput.node is StringNode stringNode)
            {
                value = stringNode.ReturnValue<string>();
                return true;
            }

            value = "";
            return false;
        }
        
        private bool GetVectorValue(out Vector4 value)
        {
            var conditionInput = GetConnection(PortDirection.Input, typeof(Vector4))[1] as SingleConnection;
            if (conditionInput.node == null)
            {
                value = new Vector4();
                return false;
            }
            
            switch (conditionInput.node)
            {
                case Vector2Node vector2Node:
                {
                    value = vector2Node.ReturnValue<Vector2>();
                    return true;
                }
                case Vector3Node vector3Node:
                {
                    value = vector3Node.ReturnValue<Vector3>();
                    return true;
                }
                case Vector4Node vector4Node:
                {
                    value = vector4Node.ReturnValue<Vector4>();
                    return true;
                }
                case RandomNode randomNode:
                {
                    value = randomNode.ReturnValue<Vector4>();
                    return true;
                }
                default:
                {
                    value = new Vector4();
                    return false;
                }
            }
        }

        protected override void OnUpdate()
        {
            SetSuccess();
        }

        public override Node GetCorrectOutput()
        {
            var output = GetConnection(PortDirection.Output, typeof(Flow))[0] as SingleConnection;
            return output.node;
        }

        protected override void OnStop()
        {
            
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as ValueChangeNode;
            if (n == null) return;

            type = n.type;
        }
    }
}