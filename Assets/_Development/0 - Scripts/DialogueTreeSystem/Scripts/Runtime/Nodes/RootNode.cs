namespace Dialogue_System.Nodes
{
    public class RootNode : Node
    {
        protected override void OnStart()
        {
            SetSuccess();
        }
        protected override void OnStop() {}

        protected override void OnUpdate() {}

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