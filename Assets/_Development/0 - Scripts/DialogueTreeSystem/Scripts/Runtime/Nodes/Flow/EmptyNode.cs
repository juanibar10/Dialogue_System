namespace Dialogue_System.Nodes
{
    public class EmptyNode : Node
    {
        protected override void OnStart() { }
        protected override void OnStop() { }

        protected override void OnUpdate()
        {
            SetSuccess();
        }
        
        public override Node GetCorrectOutput()
        {
            var output = GetConnection(PortDirection.Output, typeof(Flow))[0] as SingleConnection;
            return output.node;
        }

        protected override void CloneNode(Node node)
        {
            
        }
    }
}