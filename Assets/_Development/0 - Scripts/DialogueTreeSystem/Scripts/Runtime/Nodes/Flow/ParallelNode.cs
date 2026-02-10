using System.Collections.Generic;

namespace Dialogue_System.Nodes
{
    public class ParallelNode : Node
    {
        public bool isParallel;
        
        private readonly List<Node> _parallelNodes = new();
        private DialogueSystemManager _manager;
        
        protected override void OnStart()
        {
            if (GetConnection(PortDirection.Output)[1] is not MultiConnection) return;
            _manager = DialogueSystemManager.Instance;
    
            _parallelNodes.Clear();
            GetParallelNodes();

            // Add all parallel nodes to the active nodes in the manager
            foreach (var parallelNode in _parallelNodes)
            {
                _manager.AddParallelLine(parallelNode);
            }
        }

        public List<Node> GetParallelNodes()
        {
            if (GetConnection(PortDirection.Output)[1] is not MultiConnection nodesConnection) return null;
            
            foreach (var singleConnection in nodesConnection.connections)
            {
                if(singleConnection.node != null && !_parallelNodes.Contains(singleConnection.node))
                    _parallelNodes.Add(singleConnection.node);
            }

            return _parallelNodes;
        }
        
        protected override void OnUpdate()
        {
            if (!isParallel)
            {
                var allProcessed = true;
            
                foreach (var parallelNode in _parallelNodes)
                {
                    if (_manager.CheckContainsLine(parallelNode)) allProcessed = false;
                }
            
                if (allProcessed) SetSuccess();
            }
            else SetSuccess();
        }
        
        public override Node GetCorrectOutput()
        {
            var output = GetConnection(PortDirection.Output)[0] as SingleConnection;
            return output?.node;
        }

        protected override void OnStop() { }
        protected override void CloneNode(Node node) { }
    }
}