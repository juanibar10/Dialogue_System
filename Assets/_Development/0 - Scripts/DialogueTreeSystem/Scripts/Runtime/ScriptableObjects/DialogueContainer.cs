using System;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System.Nodes;
using Sirenix.OdinInspector;
using UnityEngine;
using Node = Dialogue_System.Nodes.Node;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Dialogue_System
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Container", menuName = "Dialogue System/Dialogues/Container", order = 0)][Serializable]
    public class DialogueContainer : ScriptableObject
    {
        [ReadOnly]
        public int ID;

        public RootNode rootNode;

        public List<Node> nodes = new();

        [HideInInspector] public bool showMinimap;
        [HideInInspector] public bool showBlackboard;
        
        public Vector3 lastViewPos;
        public Vector3 lastViewZoom = Vector3.one;
        public DialogueSystemManager manager;

        public bool containerComplete => CheckContainerEnded();

        private bool CheckContainerEnded()
        {
            if (manager == null) manager = DialogueSystemManager.Instance;
            
            // Check the root node
            if (rootNode != null && manager.ActivesNodes.ContainsKey(rootNode))
                return false;

            // If only the root node exists, the container is considered ended
            if (nodes.Count <= 1)
                return true;

            // Check parallel and subdialogue nodes in a single loop
            foreach (var n in nodes)
            {
                if (n is ParallelNode parallelNode)
                {
                    // Check if any parallel node's outputs are active
                    foreach (var output in parallelNode.GetParallelNodes())
                    {
                        if (manager.ActivesNodes.ContainsKey(output))
                            return false;
                    }
                }
                else if (n is SubdialogueNode subdialogue)
                {
                    // Check if the subdialogue's root node is active
                    if (subdialogue.container?.rootNode != null &&
                        manager.ActivesNodes.ContainsKey(subdialogue.container.rootNode))
                        return false;
                }
            }

            // If none of the nodes are active, the container has ended
            return true;
        }

        #region Editor

#if UNITY_EDITOR
        private bool initialized;

        public void Initialize()
        {
            if (initialized) return;

            initialized = true;

            rootNode = CreateNode(typeof(RootNode)) as RootNode;
        }

        public Node CreateNode(Type type)
        {
            var node = CreateInstance(type) as Node;
            
            node.name = type.Name;
            node.guid = GUID.Generate().ToString();
            nodes.Add(node);
            node.container = this;

            AssetDatabase.AddObjectToAsset(node, this);
            node.hideFlags = HideFlags.HideInHierarchy;

            var recordName = "Add " + node.name;
            Undo.RecordObject(node, recordName);
            EditorUtility.SetDirty(node);
            AssetDatabase.SaveAssets();
            return node;
        }

        public void DeleteNode(Node node)
        {
            Undo.RecordObject(this, "Delete Nodes");
            nodes.Remove(node);
            Undo.DestroyObjectImmediate(node);
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }


        public static void AddChild(SingleConnection start, Node target)
        {
            if (target == null) return;

            var targetConnection = new SingleConnection(target, start.port, start.connectionEdge);
            var startConnection = new SingleConnection(start.node, start.connectionEdge.input, start.connectionEdge);

            var recordName = "Add Connection from " + start.node.name + " to " + target.name;
            Undo.SetCurrentGroupName(recordName);
            
            Undo.RecordObject(start.node, recordName);
            Undo.RecordObject(target, recordName);
            
            start.node.SetConnection(targetConnection);
            target.SetConnection(startConnection);
            
            EditorUtility.SetDirty(start.node);
            EditorUtility.SetDirty(target);
            
            Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static void RemoveChild(Node start, SingleConnection target)
        {
            if (start == null)
            {
                Debug.Log("start = null");
                return;
            }

            var targetConnection =
                new SingleConnection(target.node, target.connectionEdge.output, target.connectionEdge);
            var startConnection = new SingleConnection(start, target.connectionEdge.input, target.connectionEdge);

            start.RemoveConnection(targetConnection);
            target.node.RemoveConnection(startConnection);
        }

#endif

        #endregion


        public List<SingleConnection> GetChildren(Node parent)
        {
            var children = new List<SingleConnection>();
            if (parent == null) return children;

            foreach (var connection in parent.ports)
            {
                if (connection is SingleConnection singleConnection)
                {
                    if (singleConnection.port.direction == PortDirection.Output)
                    {
                        if (singleConnection.node != null)
                            children.Add(singleConnection);
                    }
                }
                else if (connection is MultiConnection multiConnection)
                {
                    foreach (var singleConnect in multiConnection.connections)
                    {
                        if (singleConnect.port.direction == PortDirection.Output)
                        {
                            if (singleConnect.node != null)
                                children.Add(singleConnect);
                        }
                    }
                }
            }

            return children;
        }

        public void ResetAllNodes(DialogueSystemManager dialogueManager, bool resetRootNode = true)
        {
            manager = dialogueManager;

            foreach (var node in nodes)
            {
                if (!resetRootNode && node is RootNode) continue;
                
                node.state = DState.Running;
                node.debugState = DebugState.Start;
                node.started = false;

                if (node is not DialogueNode dialogueNode) continue;
                
                dialogueNode.isChoice = false;
            }
        }
    }
}