using System.ComponentModel;
using Dialogue_System.Nodes;
using Dialogue_System.Nodes.Input;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Nodes.Logic
{
    [Description("All")]
    public class AllNode : LogicNode
    {
        public override bool GetLogicValue()
        {
            var input = GetConnection(PortDirection.Input)[0] as MultiConnection;
            var returnValue = true;

            foreach (var connection in input.connections)
            {
                if (GetValueFromNode(connection.node)) continue;
                returnValue = false;
            }
            
            return returnValue;
        }


        private bool GetValueFromNode(Node n)
        {
            if (n == null) return false;

            return n switch
            {
                ValueNode valueNode => !valueNode.IsDefault(),
                RandomNode randomNode => randomNode.ReturnValue<float>() != default,
                _ => false
            };
        }
    }
}