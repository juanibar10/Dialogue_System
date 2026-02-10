using Dialogue_System.Nodes.Input.Basic;
using DialogueSystem.Nodes.Logic;

namespace Dialogue_System.Nodes
{
    public class WaitForConditionNode : Node
    {
        public bool checkValue;
        
        protected override void OnStart()
        {
            ConditionValue();
        }

        protected override void OnUpdate()
        {
            if (ConditionValue() != checkValue) return;
            
            SetSuccess();

        }

        private bool ConditionValue()
        {
            var conditionInput = GetConnection(PortDirection.Input, typeof(bool))[0] as SingleConnection;

            if (conditionInput.node == null) return false;

            var conditionValue = conditionInput.node switch
            {
                LogicNode logicNode => LogicNode.GetLocicNodeValue(logicNode),
                BooleanNode booleanNode => booleanNode.ReturnValue<bool>(),
                RandomNode randomNode => randomNode.ReturnValue<bool>(),
                _ => false
            };

            return conditionValue;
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
            var n = node as WaitForConditionNode;
            if (n == null) return;

            checkValue = n.checkValue;
        }
    }
}