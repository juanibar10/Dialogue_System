using UnityEngine;

namespace Dialogue_System.Nodes
{
    public class SubdialogueNode : Node
    {
        public DialogueContainer subdialogue;
        
        private DialogueSystemManager _manager;
        private bool _firstUpdatePassed;
        
        protected override void OnStart()
        {
            if(subdialogue == null)
            {
                SetSuccess();
                return;
            }
            
            var rootNode = subdialogue.rootNode;
            _manager = DialogueSystemManager.Instance;
            
            if(rootNode == null)
            {
                SetSuccess();
                return;
            }

            subdialogue.ResetAllNodes(_manager);
            
            _firstUpdatePassed = false;
            _manager.AddParallelLine(rootNode);
        }

        protected override void OnUpdate()
        {
            // Espera un frame antes de comenzar a comprobar la condición
            if (!_firstUpdatePassed)
            {
                _firstUpdatePassed = true;
                return;
            }
            
            if(subdialogue.containerComplete) SetSuccess();
        }

        protected override void OnStop() { }
        
        public override Node GetCorrectOutput()
        {
            var output = GetConnection(PortDirection.Output)[0] as SingleConnection;
            return output?.node;
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as SubdialogueNode;
            if (n == null) return;

            subdialogue = n.subdialogue;
        }
    }
}