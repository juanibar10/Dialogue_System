using System;

namespace Dialogue_System.Nodes.Input.Basic
{
    public enum ConstantValue
    {
        PI,
        Tau,
        Phi,
        E,
        Sqrt2
    }
    
    public class ConstantNode : ValueNode
    {
        public ConstantValue constant;

        private const float _Phi = 1.61803398F;
        private const float _Sqrt2 = 1.41421356F;
        
        public override T ReturnValue<T>()
        {
            return constant switch
            {
                ConstantValue.PI => (T)Convert.ChangeType(System.Math.PI, typeof(T)),
                ConstantValue.Tau => (T)Convert.ChangeType(2 * System.Math.PI, typeof(T)),
                ConstantValue.Phi => (T)Convert.ChangeType(_Phi, typeof(T)),
                ConstantValue.E => (T)Convert.ChangeType(System.Math.E, typeof(T)),
                ConstantValue.Sqrt2 => (T)Convert.ChangeType(_Sqrt2, typeof(T)),
                _ => (T)Convert.ChangeType(0, typeof(T))
            };
        }
        

        public override bool IsDefault()
        {
            var returnValue = ReturnValue<float>();
            return returnValue == default;
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as ConstantNode;
            if (n == null) return;

            constant = n.constant;
        }
        
    }
}