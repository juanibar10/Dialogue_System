namespace Dialogue_System.Nodes
{
    public class GotoStartNode : Node
    {
        public Node outputNode;
        
        protected override void OnStart() { }
        protected override void OnStop() { }
        
        protected override void OnUpdate()
        {
            SetSuccess();
        }

        public override Node GetCorrectOutput()
        {
            return outputNode;
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as GotoStartNode;
            if (n == null) return;

            outputNode = n.outputNode;
        }
    }
}