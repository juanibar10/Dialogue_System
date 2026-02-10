using System.ComponentModel;
using Dialogue_System.Nodes;

namespace DialogueSystem.Nodes.Logic
{
    [Description("Is Infinite")]
    public class IsInfiniteNode : LogicNode
    {
        public override bool GetLogicValue()
        {
            var input = GetConnection(PortDirection.Input)[0] as SingleConnection;
            var value = GetFloatNodeValue(input.node);

            return float.IsInfinity(value);
        }
    }
}