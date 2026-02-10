using System.Collections.Generic;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class GotoStartNodeView : InputNodeView
    {
        public DropdownField dropdownMenu;

        public GotoStartNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Goto Start";
            nodeType = NodeType.Flow;
            GeneratePorts(Port.Capacity.Multi, typeof(Flow));
            
            dropdownMenu = new DropdownField
            {
                choices = GetChoices()
            };

            var gotoEndNodes = _graphView.Query<GotoEndNodeView>().ToList();
            if (gotoEndNodes.Count > 0)
            {
                gotoEndNodes.ForEach(n =>
                {
                    var gotoEndNode = n.node as GotoEndNode;
                    var thisNode = node as GotoStartNode;
                    if (thisNode == null) return;

                    dropdownMenu?.SetValueWithoutNotify(thisNode.outputNode == gotoEndNode
                        ? gotoEndNode.id.ToString()
                        : "None");
                });
            }
            else
            {
                dropdownMenu?.SetValueWithoutNotify("None");
            }
            
            
            dropdownMenu.RegisterValueChangedCallback(evt =>
            {
                _graphView.Query<GotoEndNodeView>().ForEach( n =>
                {
                    var gotoEndNode = n.node as GotoEndNode;
                    var thisNode = node as GotoStartNode;
                    
                    if (int.TryParse(evt.newValue, out var newId))
                    {
                        if (gotoEndNode.id == newId)
                        {
                            thisNode.outputNode = gotoEndNode;
                        }
                    }
                    else
                    {
                        thisNode.outputNode = null;
                    }
                });
            });

            mainContainer.Add(dropdownMenu);

            _graphView.onNodeDestroyFromView += UpdateChoices;
        }

        public void UpdateChoices()
        {
            if (dropdownMenu == null) return;

            dropdownMenu.choices = GetChoices();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            _graphView.onNodeDestroyFromView -= UpdateChoices;
        }

        private List<string> GetChoices()
        {
            var choices = new List<string>();
            choices.Add("None");
            _graphView.Query<GotoEndNodeView>().ForEach( n =>
            {
                if (!n.isBeingDeleted)
                {
                    var gotoEndNode = n.node as GotoEndNode;
                    choices.Add(gotoEndNode.id.ToString());
                }
            });
            
            return choices;
        }
    }
}