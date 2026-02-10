using UnityEngine;

namespace Dialogue_System.Nodes
{
    public class GotoEndNode : Node
    {
        [HideInInspector] public int id;
        
        protected override void OnStart()
        {
        }

        protected override void OnStop()
        {
            container.ResetAllNodes(container.manager);
        }
        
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
            var n = node as GotoEndNode;
            if (n == null) return;

            id = n.id;
        }
    }
}