using System;

namespace Dialogue_System.Nodes.Math.Basic
{
    public class SquareNode : MathNode
    {
        public override float ReturnValue()
        {
            var a = GetConnection(PortDirection.Input, typeof(float))[0] as SingleConnection;
            var b = GetConnection(PortDirection.Input, typeof(float))[1] as SingleConnection;

            var aValue = GetFloatNodeValue(a.node);
            var bValue = GetFloatNodeValue(b.node);

            var returnValue = MathF.Pow(aValue, 1 / bValue);
            
            return returnValue;
        }
    }
}