using Dialogue_System.Nodes.Input.Basic;
using DialogueSystem.Nodes.Logic;

namespace Dialogue_System.Nodes
{
    public class BranchNode : Node
    {
        private bool _outputValue;
        
        protected override void OnStart() { }
        protected override void OnStop() { }

        protected override void OnUpdate()
        {
            SetSuccess();
        }

        public override Node GetCorrectOutput()
        {
            ConditionValue();
            
            var trueOutput = GetConnection(PortDirection.Output)[0] as SingleConnection;
            var falseOutput = GetConnection(PortDirection.Output)[1] as SingleConnection;
            
            var outputNode = _outputValue ? trueOutput?.node : falseOutput?.node;
            return outputNode;
        }

        private void ConditionValue()
        {
            var conditionInput = GetConnection(PortDirection.Input, typeof(bool))[0] as SingleConnection;
            
            _outputValue = false;

            if (conditionInput?.node == null) return;

            _outputValue = conditionInput.node switch
            {
                LogicNode logicNode => LogicNode.GetLocicNodeValue(logicNode),
                BooleanNode booleanNode => booleanNode.ReturnValue<bool>(),
                RandomNode randomNode => randomNode.ReturnValue<bool>(),
                _ => _outputValue
            };
        }


        protected override void CloneNode(Node node)
        {
            
        }
    }
}