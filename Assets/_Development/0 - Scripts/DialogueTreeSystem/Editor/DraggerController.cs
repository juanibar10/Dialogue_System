
/*
[InitializeOnLoad]
public class DraggerController: Editor
{
    private static bool _CanDrop;
    private static List<Object> _DraggedObjects = new List<Object>();
    private static ScriptableObject _ScriptableObject;
    
    static DraggerController()
    {
        EditorApplication.update += Update;
    }

    static void Update()
    {
        
        if(DragAndDrop.objectReferences.Length > 0)
        {
            _CanDrop = true;
            _DraggedObjects = DragAndDrop.objectReferences.ToList();
        }

        if (_CanDrop && DragAndDrop.objectReferences.Length <= 0)
        {
            _CanDrop = false;
            
            if (EditorWindow.mouseOverWindow is not DialogueSystemWindow dialogueSystemWindow) return;
            
            var graphView = dialogueSystemWindow.dialogueView;
            graphView.onNodeCreated += SetData;

            var position = Vector2.zero;

            foreach (var draggedObject in _DraggedObjects)
            {
                switch (draggedObject)
                {
                    case BooleanData booleanData:
                    {
                        _ScriptableObject = booleanData;
                    
                        var node = graphView.CreateNode(typeof(BooleanNode), position) as BooleanNode;
                    
                        node.data = booleanData;

                        break;
                    }
                    case Character character:
                    {
                        _ScriptableObject = character;
                    
                        var node = graphView.CreateNode(typeof(CharacterNode), position) as CharacterNode;
                    
                        node.value = character;
                        break;
                    }
                    case FloatData floatData:
                    {
                        _ScriptableObject = floatData;
                    
                        var node = graphView.CreateNode(typeof(FloatNode), position) as FloatNode;
                    
                        node.data = floatData;
                        break;
                    }
                    case DialogueEvent dialogueEvent:
                    {
                        _ScriptableObject = dialogueEvent;
                    
                        var node = graphView.CreateNode(typeof(EventValueNode), position) as EventValueNode;
                    
                        node.value = dialogueEvent;
                        break;
                    }
                    case StringData stringData:
                    {
                        _ScriptableObject = stringData;
                    
                        var node = graphView.CreateNode(typeof(StringNode), position) as StringNode;
                    
                        node.data = stringData;
                        break;
                    }
                    case ColorData colorData:
                    {
                        _ScriptableObject = colorData;
                    
                        var node = graphView.CreateNode(typeof(ColorNode), position) as ColorNode;
                    
                        node.data = colorData;
                        break;
                    }
                    case IntData intData:
                    {
                        _ScriptableObject = intData;
                    
                        var node = graphView.CreateNode(typeof(IntNode), position) as IntNode;
                    
                        node.data = intData;
                        break;
                    }
                    case Vector2Data vector2Data:
                    {
                        _ScriptableObject = vector2Data;
                    
                        var node = graphView.CreateNode(typeof(Vector2Node), position) as Vector2Node;
                    
                        node.data = vector2Data;
                        break;
                    }
                    case Vector3Data vector3Data:
                    {
                        _ScriptableObject = vector3Data;
                    
                        var node = graphView.CreateNode(typeof(Vector3Node), position) as Vector3Node;
                    
                        node.data = vector3Data;
                        break;
                    }
                    case Vector4Data vector4Data:
                    {
                        _ScriptableObject = vector4Data;
                    
                        var node = graphView.CreateNode(typeof(Vector4Node), position) as Vector4Node;
                    
                        node.data = vector4Data;
                        break;
                    }
                }
            }
                
            graphView.onNodeCreated -= SetData;
        }
        
    }

    private static void SetData(NodeView view)
    {
        switch (view)
        {
            case BooleanNodeView booleanNodeView:
            {
                booleanNodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case CharacterNodeView characterNodeView:
            {
                characterNodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case ColorNodeView colorNodeView:
            {
                colorNodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case EventValueNodeView eventNodeView:
            {
                eventNodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case FloatNodeView floatNodeView:
            {
                floatNodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case IntNodeView intNodeView:
            {
                intNodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case StringNodeView stringNodeView:
            {
                stringNodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case Vector2NodeView vector2NodeView:
            {
                vector2NodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case Vector3NodeView vector3NodeView:
            {
                vector3NodeView.SetObjectField(_ScriptableObject);
                break;
            }
            case Vector4NodeView vector4NodeView:
            {
                vector4NodeView.SetObjectField(_ScriptableObject);
                break;
            }
        }
    }
}*/