using System.Collections.Generic;
using System.Linq;
using Dialogue_System;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class GotoEndNodeView : OutputNodeView
    {
        public IntegerField intField;
        [HideInInspector] public bool isBeingDeleted;
        
        public GotoEndNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Goto End";
            nodeType = NodeType.Flow;
            onNodeAddedToView += UpdateGotoStartNodeViews;
            
            GeneratePorts(Port.Capacity.Single, typeof(Flow));

            if (node == null) return;
            var n = node as GotoEndNode;

            if (ExistsID(n, n.id))
            {
                var ids = GetAllIDs(n);
                n.id = ids.Max() + 1;
            }
            
            intField = new IntegerField();
            intField.isDelayed = true;

            intField.RegisterValueChangedCallback(evt =>
            {
                if (ExistsID(n, evt.newValue))
                {
                    intField.SetValueWithoutNotify(n.id);
                }
                else
                {
                    n.id = evt.newValue;
                }
                
                UpdateGotoStartNodeViews();
            });

            intField.value = n.id;
            mainContainer.Add(intField);
        }
        

        private bool ExistsID(Node n, int value)
        {
            var allGotoEndNodes = GetAllGotoEndNodes(n.container);
                
            foreach (var gotoEndNode in allGotoEndNodes)
            {
                if (gotoEndNode == n) continue;
                if (value != gotoEndNode.id) continue;

                return true;
            }

            return false;
        }

        private void UpdateGotoStartNodeViews()
        {
            _graphView.Query<GotoStartNodeView>().ForEach(view =>
            {
                view.UpdateChoices();
            });
        }
        
        private List<int> GetAllIDs(Node n)
        {
            var allGotoEndNodes = GetAllGotoEndNodes(n.container);
            return allGotoEndNodes.Select(gotoEndNode => gotoEndNode.id).ToList();
        }

        public static List<GotoEndNode> GetAllGotoEndNodes(DialogueContainer c)
        {
            var allGotoEndNodes = new List<GotoEndNode>();
            foreach (var n in c.nodes)
            {
                if (n is GotoEndNode gotoEndNode)
                    allGotoEndNodes.Add(gotoEndNode);
            }

            return allGotoEndNodes;
        }

        protected override void OnValuesChanged()
        {
            if (node == null) return;
            
            var n = node as GotoEndNode;
            intField?.SetValueWithoutNotify(n.id);
            UpdateGotoStartNodeViews();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            isBeingDeleted = true;
            onNodeAddedToView -= UpdateGotoStartNodeViews;
        }
    }
    
}