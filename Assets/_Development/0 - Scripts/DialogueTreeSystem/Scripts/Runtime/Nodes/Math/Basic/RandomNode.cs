using System;
using Dialogue_System;
using Dialogue_System.Nodes;
using Dialogue_System.Nodes.Input.Basic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DialogueSystem.Nodes.Logic
{
    public enum RandomType
    {
        Boolean,
        Color,
        Number,
        Vector
    }
    
    public class RandomNode : Node
    {
        public RandomType type;

        private bool _boolValue;
        private Color32 _colorValue;
        private float _numberValue;
        private Vector4 _vectorValue;

        protected override void OnStart() { }
        protected override void OnStop() { }

        protected override void OnUpdate()
        {
            SetSuccess();
        }

        protected override void CloneNode(Node node)
        {
            var rNode = node as RandomNode;
            if (rNode == null) return;
            
            type = rNode.type;
            _boolValue = rNode._boolValue;
            _colorValue = rNode._colorValue;
            _numberValue = rNode._numberValue;
            _vectorValue = rNode._vectorValue;
        }

        private void DoRandom()
        {
            _boolValue = false;
            _colorValue = new Color32();
            _numberValue = 0;
            _vectorValue = new Vector4();
            
            var min = (GetConnection(PortDirection.Input, DialogueDatabase.GetTypeFromRandom(type))[0] as SingleConnection).node;
            var max =  (GetConnection(PortDirection.Input, DialogueDatabase.GetTypeFromRandom(type))[1] as SingleConnection).node;
            
            switch (type)
            {
                case RandomType.Boolean:
                {
                    _boolValue = Random.Range(0, 2) != 0;
                    break;
                }
                case RandomType.Color:
                {

                    Color32 minValue;
                    switch (min)
                    {
                        case ColorNode colorNode:
                            minValue = colorNode.ReturnValue<Color32>();
                            break;
                        case RandomNode randomNode:
                            minValue = randomNode.ReturnValue<Color32>();
                            break;
                        default:
                            minValue = new Color32();
                            break;
                    }

                    Color32 maxValue;
                    switch (max)
                    {
                        case ColorNode colorNode:
                            maxValue = colorNode.ReturnValue<Color32>();
                            break;
                        case RandomNode randomNode:
                            maxValue = randomNode.ReturnValue<Color32>();
                            break;
                        default:
                            maxValue = new Color32();
                            break;
                    }

                    _colorValue = new Color32((byte)Random.Range(minValue.r, maxValue.r), (byte)Random.Range(minValue.g, maxValue.g),
                        (byte)Random.Range(minValue.b, maxValue.b), (byte)Random.Range(minValue.a, maxValue.a));
                    break;
                }
                case RandomType.Number:
                {
                    float minValue;
                    switch (min)
                    {
                        case FloatNode node:
                            minValue = node.ReturnValue<float>();
                            break;
                        case IntNode node:
                            minValue = node.ReturnValue<int>();
                            break;
                        case RandomNode node:
                            minValue = node.ReturnValue<float>();
                            break;
                        default:
                            minValue = 0f;
                            break;
                    }

                    float maxValue;
                    switch (max)
                    {
                        case FloatNode node:
                            maxValue = node.ReturnValue<float>();
                            break;
                        case IntNode node:
                            maxValue = node.ReturnValue<int>();
                            break;
                        case RandomNode node:
                            maxValue = node.ReturnValue<float>();
                            break;
                        default:
                            maxValue = 0f;
                            break;
                    }

                    _numberValue = Random.Range(minValue, maxValue);
                    break;
                }
                case RandomType.Vector:
                {
                    Vector4 minValue;
                    switch (min)
                    {
                        case Vector2Node node:
                            minValue = node.ReturnValue<Vector2>();
                            break;
                        case Vector3Node node:
                            minValue = node.value;
                            break;
                        case Vector4Node node:
                            minValue = node.value;
                            break;
                        case RandomNode node:
                            minValue = node.ReturnValue<Vector4>();
                            break;
                        default:
                            minValue = new Vector4();
                            break;
                    }

                    Vector4 maxValue;
                    switch (max)
                    {
                        case Vector2Node node1:
                            maxValue = node1.ReturnValue<Vector2>();
                            break;
                        case Vector3Node node2:
                            maxValue = node2.value;
                            break;
                        case Vector4Node node3:
                            maxValue = node3.value;
                            break;
                        case RandomNode node4:
                            maxValue = node4.ReturnValue<Vector4>();
                            break;
                        default:
                            maxValue = new Vector4();
                            break;
                    }

                    _vectorValue = new Vector4(Random.Range(minValue.x, maxValue.x), Random.Range(minValue.y, maxValue.y),
                        Random.Range(minValue.z, maxValue.z), Random.Range(minValue.w, maxValue.w));
                    break;
                }
                default: return;
            }
        }

        public T ReturnValue<T>()
        {
            DoRandom();
            return type switch
            {
                RandomType.Boolean => (T)Convert.ChangeType(GetBool(), typeof(T)),
                RandomType.Color => (T)Convert.ChangeType(GetColor(), typeof(T)),
                RandomType.Number => (T)Convert.ChangeType(GetNumber(), typeof(T)),
                RandomType.Vector => (T)Convert.ChangeType(GetVector(), typeof(T)),
                _ => (T)Convert.ChangeType(GetBool(), typeof(T))
            };
        }

        private bool GetBool()
        {
            return _boolValue;
        }

        private Color32 GetColor()
        {
            return _colorValue;
        }

        private float GetNumber()
        {
            return _numberValue;
        }

        private Vector4 GetVector()
        {
            return _vectorValue;
        }
    }
}