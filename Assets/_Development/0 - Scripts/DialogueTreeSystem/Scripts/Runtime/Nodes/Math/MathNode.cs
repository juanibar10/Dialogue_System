using Dialogue_System.Nodes.Input.Basic;
using DialogueSystem.Nodes.Logic;

namespace Dialogue_System.Nodes.Math
{
    public abstract class MathNode : Node
    {
        protected override void OnStart()
        {
        }

        protected override void OnStop()
        {
        }

        protected override void OnUpdate()
        {
            SetSuccess();
        }

        public abstract float ReturnValue();

        public static float GetFloatNodeValue(Node node)
        {
            if (node == null) return 0;
            
            return node switch
            {
                ConstantNode cNode => cNode.ReturnValue<float>(),
                FloatNode fNode => fNode.ReturnValue<float>(),
                IntNode iNode => iNode.ReturnValue<float>(),
                TimeNode tNode => tNode.ReturnValue<float>(),
                RandomNode rNode => rNode.ReturnValue<float>(),
                MathNode rNode => rNode.ReturnValue(),
                _ => 0
            };
        }

        protected override void CloneNode(Node node)
        {
            
        }
    }
}