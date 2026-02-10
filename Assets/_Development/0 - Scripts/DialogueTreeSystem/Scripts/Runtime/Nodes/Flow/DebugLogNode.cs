using Dialogue_System.Nodes.Input.Basic;
using UnityEngine;

namespace Dialogue_System.Nodes
{
    public class DebugLogNode : Node
    {

        #region Variables Automaticas

        [TextArea(3,10)]
        public string message = "Hello World!";

        #endregion

        #region Variables Propias
        
        private string _logMessage;

        #endregion

        protected override void OnStart()
        {
            var logInput = GetConnection(PortDirection.Input, typeof(string))[0] as SingleConnection;
            if (logInput.node != null)
            {
                var node = logInput.node as StringNode;
                _logMessage = node.ReturnValue<string>();
            }
            else
            {
                _logMessage = message;
            }
            
            Debug.Log($"OnStart: {_logMessage}");
        }

        protected override void OnStop()
        {
        }

        protected override void OnUpdate()
        {
            SetSuccess();
        }

        public override Node GetCorrectOutput()
        {
            var output = GetConnection(PortDirection.Output, typeof(Flow))[0] as SingleConnection;
            return output?.node;
        }

        protected override void CloneNode(Node node)
        {
            var n = node as DebugLogNode;
            if (n == null) return;

            message = n.message;
        }
    }
}