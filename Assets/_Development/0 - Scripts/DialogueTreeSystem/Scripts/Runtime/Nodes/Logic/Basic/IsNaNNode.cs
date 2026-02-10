using System.ComponentModel;
using Dialogue_System.Nodes;

namespace DialogueSystem.Nodes.Logic
{
    [Description("Is NaN")]
    public class IsNaNNode : LogicNode
    {
        public override bool GetLogicValue()
        {
            var input = GetConnection(PortDirection.Input)[0] as SingleConnection;
            var node = input.node;
            var value = GetFloatNodeValue(node);

            return float.IsNaN(value);
        }
    }
}