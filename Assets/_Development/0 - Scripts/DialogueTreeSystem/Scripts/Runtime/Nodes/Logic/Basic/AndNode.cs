using System.ComponentModel;
using Dialogue_System.Nodes;

namespace DialogueSystem.Nodes.Logic
{
    [Description("And")]
    public class AndNode : LogicNode
    {
        public override bool GetLogicValue()
        {
            var aValue = GetBoolNodeValue(GetConnection(PortDirection.Input)[0] as SingleConnection);
            var bValue = GetBoolNodeValue(GetConnection(PortDirection.Input)[1] as SingleConnection);

            return aValue && bValue;
        }
    }
}