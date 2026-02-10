using System.ComponentModel;
using Dialogue_System.Nodes;

namespace DialogueSystem.Nodes.Logic
{
    [Description("Not")]
    public class NotNode : LogicNode
    {
        public override bool GetLogicValue()
        {
            var inputValue = GetBoolNodeValue(GetConnection(PortDirection.Input)[0] as SingleConnection);
            
            return !inputValue;
        }
    }
}