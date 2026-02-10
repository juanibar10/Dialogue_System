using System;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Dialogue_System;
using Dialogue_System.Editor.Manipulators;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using DialogueSystem.Editor.NodeViews;
using DialogueSystem.Runtime.ScriptableObjects;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class NodeCreationWindow : EditorWindow
{
    private Vector2 scrollPos;
    private bool showPortConfigurations = true;
    private bool showVariablesConfigurations = true;
    private Type classType;
    
    
    private string newClassName = "MyNewNodeView";
    private NodeType nodeType = NodeType.Flow;
    private List<PortConfig> portConfigs = new();
    private List<VariableConfig> variableConfigs = new();

    [MenuItem("Window/Node View Creation")]
    public static void ShowWindow()
    {
        GetWindow(typeof(NodeCreationWindow), false, "Node Creation Window");
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        
        var myStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 15,
            fontStyle = FontStyle.Bold
        };

        // Create a label with this style
        EditorGUILayout.LabelField("Node Type", myStyle);
        
        EditorGUILayout.Space();
        
        EditorGUILayout.BeginVertical();
        
        EditorGUILayout.BeginHorizontal();
        
        var nodeViewsType = Assembly.GetAssembly(typeof(NodeView))
                    .GetTypes()
                    .Where(t => t.IsSubclassOf(typeof(NodeView)) && !t.IsAbstract).ToList();

        var nodeViewsList = nodeViewsType.Select(type => type.ToString()).ToList();
        nodeViewsList = nodeViewsList.OrderBy(s => s).ToList();
        nodeViewsList.Insert(0, "None");

        var classTypeName = classType == null ? "None" : classType.ToString();
        var currentNodeViewIndex = nodeViewsList.IndexOf(classTypeName);

        // Display a popup with the matching types
        var selectedNodeViewIndex = EditorGUILayout.Popup("Selected Node View", currentNodeViewIndex, nodeViewsList.ToArray());

        // Update the port type if a different type was selected
        if (selectedNodeViewIndex != currentNodeViewIndex)
        {
            classType = Type.GetType(nodeViewsList[selectedNodeViewIndex]);
            if(classType != null)
            {
                newClassName = classType.Name.Replace("NodeView", "");
                LoadData();
            }
            else if (selectedNodeViewIndex == 0)
            {
                newClassName = "";
                nodeType = NodeType.Flow;
                
                portConfigs.Clear();
                variableConfigs.Clear();
            }
        }
        EditorGUILayout.EndHorizontal();


        newClassName = EditorGUILayout.TextField("Class Name", newClassName);

        // Added EnumPopup for NodeType
        nodeType = (NodeType)EditorGUILayout.EnumPopup("Node Type", nodeType);

        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Configuration", myStyle);
        
        EditorGUILayout.Space(5);
        
        showPortConfigurations = EditorGUILayout.Foldout(showPortConfigurations, "Port Configurations", true,
            EditorStyles.foldoutHeader);

        if (showPortConfigurations)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            for (int i = 0; i < portConfigs.Count; i++)
            {
                EditorGUILayout.Space();
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                
                EditorGUILayout.BeginVertical(GUILayout.MaxWidth(40), GUILayout.MaxHeight(40));

                
                GUI.enabled = i > 0;
                Texture2D texture = Resources.Load<Texture2D>("up");
                
                if (GUILayout.Button(texture, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    (portConfigs[i], portConfigs[i - 1]) = (portConfigs[i - 1], portConfigs[i]);
                }

                GUI.enabled =  i < portConfigs.Count - 1;
                
                Texture2D texture1 = Resources.Load<Texture2D>("down");
                if (GUILayout.Button(texture1, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    (portConfigs[i], portConfigs[i + 1]) = (portConfigs[i + 1], portConfigs[i]);
                }

                GUI.enabled = true;
                
                EditorGUILayout.EndVertical();
                
                EditorGUILayout.BeginVertical();
                portConfigs[i].PortName = EditorGUILayout.TextField("Port Name", portConfigs[i].PortName);

                var derivedTypes = Assembly.GetAssembly(typeof(DialogueScriptable))
                    .GetTypes()
                    .Where(t => t.IsSubclassOf(typeof(DialogueScriptable)) && !t.IsAbstract).ToList();

                var matchingTypes = new List<string>
                {
                    typeof(bool).ToString(),
                    typeof(Color32).ToString(),
                    "System.Float",
                    typeof(int).ToString(),
                    typeof(string).ToString(),
                    typeof(Vector2).ToString(),
                    typeof(Vector3).ToString(),
                    typeof(Vector4).ToString(),
                    typeof(Flow).ToString()
                };
                
                matchingTypes.AddRange(derivedTypes.Select(type => type.ToString()));

                matchingTypes.Remove("DialogueSystem.ScriptableObjects.ColorData");
                matchingTypes.Remove("DialogueSystem.ScriptableObjects.IntData");
                matchingTypes.Remove("DialogueSystem.ScriptableObjects.Vector2Data");
                matchingTypes.Remove("DialogueSystem.ScriptableObjects.Vector3Data");
                matchingTypes.Remove("DialogueSystem.ScriptableObjects.Vector4Data");
                matchingTypes.Remove("Dialogue_System.BooleanData");
                matchingTypes.Remove("Dialogue_System.FloatData");
                matchingTypes.Remove("Dialogue_System.StringData");

                matchingTypes = matchingTypes.OrderBy(s => s).ToList();

                int currentTypeIndex = matchingTypes.IndexOf(portConfigs[i].PortType);

                // Display a popup with the matching types
                int selectedTypeIndex = EditorGUILayout.Popup("Port Type", currentTypeIndex, matchingTypes.ToArray());

                // Update the port type if a different type was selected
                if (selectedTypeIndex != currentTypeIndex)
                {
                    portConfigs[i].PortType = matchingTypes[selectedTypeIndex];
                }

                portConfigs[i].IsInput = EditorGUILayout.Toggle("Is Input", portConfigs[i].IsInput);
                portConfigs[i].Capacity = (Port.Capacity)EditorGUILayout.EnumPopup("Capacity", portConfigs[i].Capacity);
                EditorGUILayout.EndVertical();
                if (GUILayout.Button("Remove Port", GUILayout.Width(100), GUILayout.Height(80)))
                {
                    portConfigs.RemoveAt(i);
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
        }
        
        EditorGUILayout.Space();
        if (GUILayout.Button("Add Port"))
        {
            portConfigs.Add(new PortConfig());
        }
        
        EditorGUILayout.Space();
        
        showVariablesConfigurations = EditorGUILayout.Foldout(showVariablesConfigurations, "Variable Configurations", true,
            EditorStyles.foldoutHeader);

        if (showVariablesConfigurations)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            for (var i = 0; i < variableConfigs.Count; i++)
            {
                EditorGUILayout.Space();
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                
                EditorGUILayout.BeginVertical(GUILayout.MaxWidth(30), GUILayout.MaxHeight(30));
                
                GUI.enabled = i > 0;
                Texture2D texture = Resources.Load<Texture2D>("up");
                
                if (GUILayout.Button(texture, GUILayout.Width(30), GUILayout.Height(30)))
                {
                    (variableConfigs[i], variableConfigs[i - 1]) = (variableConfigs[i - 1], variableConfigs[i]);
                }

                GUI.enabled =  i < portConfigs.Count - 1;
                
                Texture2D texture1 = Resources.Load<Texture2D>("down");
                if (GUILayout.Button(texture1, GUILayout.Width(30), GUILayout.Height(30)))
                {
                    (variableConfigs[i], variableConfigs[i + 1]) = (variableConfigs[i + 1], variableConfigs[i]);
                }

                GUI.enabled = true;
                
                EditorGUILayout.EndVertical();
                
                EditorGUILayout.BeginVertical();
                
                variableConfigs[i].VariableName = EditorGUILayout.TextField("Variable Name", variableConfigs[i].VariableName);

                var portNames = new List<string>();
                foreach (var config in portConfigs)
                {
                    if (!config.IsInput) continue;
                    portNames.Add(config.PortName);
                }

                portNames.Insert(0, "None");

                int currentPortNameIndex = portNames.IndexOf(variableConfigs[i].DependandPortName);

                // Display a popup with the matching types
                int selectedPortNameIndex = EditorGUILayout.Popup("Dependant Port Name", currentPortNameIndex, portNames.ToArray());

                // Update the port type if a different type was selected
                if (selectedPortNameIndex != currentPortNameIndex)
                {
                    variableConfigs[i].DependandPortName = portNames[selectedPortNameIndex];
                }

                if (!portNames.Contains(variableConfigs[i].DependandPortName))
                    variableConfigs[i].DependandPortName = "None";

                var matchingTypes = new List<string>
                {
                    typeof(bool).ToString(),
                    typeof(Color32).ToString(),
                    "System.Float",
                    typeof(int).ToString(),
                    typeof(string).ToString(),
                    typeof(Vector2).ToString(),
                    typeof(Vector3).ToString(),
                    typeof(Vector4).ToString()
                };

                var derivedTypes = Assembly.GetAssembly(typeof(DialogueScriptable))
                    .GetTypes()
                    .Where(t => t.IsSubclassOf(typeof(DialogueScriptable)) && !t.IsAbstract).ToList();

                matchingTypes.AddRange(derivedTypes.Select(type => type.ToString()));

                matchingTypes = matchingTypes.OrderBy(s => s).ToList();


                int currentTypeIndex = matchingTypes.IndexOf(variableConfigs[i].VariableType);

                // Display a popup with the matching types
                int selectedTypeIndex = EditorGUILayout.Popup("Variable Type", currentTypeIndex, matchingTypes.ToArray());

                // Update the port type if a different type was selected
                if (selectedTypeIndex != currentTypeIndex)
                {
                    variableConfigs[i].VariableType = matchingTypes[selectedTypeIndex];
                }
                
                EditorGUILayout.EndVertical();
                if (GUILayout.Button("Remove Variable", GUILayout.Width(120), GUILayout.Height(60)))
                {
                    variableConfigs.RemoveAt(i);
                }
                
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
        }
        
        EditorGUILayout.Space();
        if (GUILayout.Button("Add Variable"))
        {
            variableConfigs.Add(new VariableConfig());
        }
        
        
        EditorGUILayout.Space(5);
        
        GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(5));

        
        EditorGUILayout.Space();

        if (GUILayout.Button("Create NodeView Class", GUILayout.Height(40)))
        {
            CreateNodeViewClass(newClassName + "NodeView", portConfigs, variableConfigs);
            CreateNodeClass(newClassName + "Node");
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndScrollView();
    }

    private void LoadData()
    { 
        if (classType != null)
        {
            var instance = (NodeView)Activator.CreateInstance(classType, null, new DialogueView(true));
            portConfigs = new List<PortConfig>();
                
            nodeType = instance.nodeType;
            newClassName = classType.Name.Replace("NodeView", "");
                
            foreach (var inputPort in instance.GetPort(Direction.Input))
            {
                portConfigs.Add(new PortConfig
                {
                    PortName = inputPort.portName,
                    PortType = GetTypeString(inputPort.portType),
                    IsInput = true,
                    Capacity = inputPort.capacity
                });
            }
            
            foreach (var outputPort in instance.GetPort(Direction.Output))
            {
                portConfigs.Add(new PortConfig
                {
                    PortName = outputPort.portName,
                    PortType = GetTypeString(outputPort.portType),
                    IsInput = false,
                    Capacity = outputPort.capacity
                });
            }
                
            //Configurar variables

            variableConfigs.Clear();
            foreach (var config in instance.GetVariableConfigs())
            {
                variableConfigs.Add(config);
            }
        }
        else
        {
            Debug.LogError("El script no es un subtipo de NodeView.");
        }
    }

    private string GetTypeString(Type type)
    {
        return type == typeof(float) ? "System.Float" : type.ToString();
    }

    private void CreateNodeViewClass(string className, List<PortConfig> configs, List<VariableConfig> varConfigs)
    {
        var path = Application.dataPath + "/Scripts/DialogueSystem/Editor/NodeViews/Custom/" + className + ".cs";
        var exists = File.Exists(path);

        if (!exists)
        {
            CreateNewNodeViewClass(className, configs, varConfigs, path);
            return;
        }
        
        var automaticVariablesCode = varConfigs.Aggregate("", (current, config) => current + CreateVariableField(config));
        InsertText(path, automaticVariablesCode, "AutomaticVariables");

        var nodeTypeString = $"    nodeType = NodeType.{nodeType.ToString()};";
        InsertText(path, nodeTypeString, "AutomaticNodeType");

        var automaticNodeTypeText = @"
        var n = node as {0};

        {1}
        ";
        
        var automaticFieldConfigurationCode = varConfigs.Aggregate("", (current, config) => current + CreateFieldConfiguration(config));

        var text = string.Format(automaticNodeTypeText, className.Replace("View", ""), automaticFieldConfigurationCode);
        InsertText(path, text, "AutomaticFieldConfiguration");
        
        var portsCode = configs.Aggregate("", (current, config) => current + CreatePortMethod(config));
        InsertText(path, portsCode, "AutomaticPortGeneration");
        
        var subscribeMethodCode = varConfigs.Aggregate("", (current, config) => current + CreateVariableSubscribeMethod(config));
        InsertText(path, subscribeMethodCode, "AutomaticEventSubscribe");
        
        var valuesChangeCode = varConfigs.Aggregate("", (current, config) => current + CreateValuesChangeMethod(config));
        InsertText(path, valuesChangeCode, "AutomaticValuesChanged");
        
        var onDestroyCode = varConfigs.Aggregate("", (current, config) => current + CreateVariableDesubscribeMethod(config));
        InsertText(path, onDestroyCode, "AutomaticOnDestroy");
        
        var hideAndShowMethodCode = varConfigs.Aggregate("", (current, config) => current + CreateHideAndShowMethod(config));
        InsertText(path, hideAndShowMethodCode, "AutomaticHideAndShow");
        
        var variableConfigCode = varConfigs.Aggregate("", (current, config) => current + CreateVariableConfigCode(config));
        InsertText(path, variableConfigCode, "CreationInfo");

        AssetDatabase.Refresh();
    }

    private void CreateNewNodeViewClass(string className, List<PortConfig> configs, List<VariableConfig> varConfigs, string path)
    {
        var classTemplate = $@"
using Dialogue_System.Editor.Windows;
using System.Collections.Generic;
using Dialogue_System.Nodes;
using DialogueSystem.Editor.NodeViews;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

public class {{0}} : NodeView
{{{{
    
    #region AutomaticVariables

    {{1}}
    
    #endregion   


    public {{0}}(Node node, DialogueView view) : base(node, view)
    {{{{
        title = ""{{0}}"";
        GeneratePorts();

        var inputPorts = GetPort(Direction.Input);
        var outputPorts = GetPort(Direction.Output);
        
        if (inputPorts.Count == 0) topContainer.Remove(inputContainer);
        if (outputPorts.Count == 0) topContainer.Remove(outputContainer);

        variableConfigs = new List<VariableConfig>()
        {{{{
            #region CreationInfo
            {{10}}
            #endregion
        }}}};

        #region AutomaticNodeType
        nodeType = NodeType.{{2}};
        #endregion   

        if (node == null) return;

        #region AutomaticFieldConfiguration
        var n = node as {{8}};

        {{3}}
        #endregion

    }}}}
    protected override void GeneratePorts()
    {{{{
        #region AutomaticPortGeneration
        {{4}}
        #endregion

        #region AutomaticEventSubscribe
        {{5}}
        #endregion
    }}}}

    protected override void OnValuesChanged()
    {{{{
        var n = node as {className.Replace("View", "")};

        #region AutomaticValuesChanged
        {{6}}
        #endregion
    }}}}

    public override void OnDestroy()
    {{{{
        base.OnDestroy();

        #region AutomaticOnDestroy
        {{7}}
        #endregion

    }}}} 

    #region AutomaticHideAndShow
    {{9}}
    #endregion

}}}}";
        
        var automaticVariablesCode = varConfigs.Aggregate("", (current, config) => current + CreateVariableField(config));
        var nodeTypeString = nodeType.ToString();
        var automaticFieldConfigurationCode = varConfigs.Aggregate("", (current, config) => current + CreateFieldConfiguration(config));
        var portsCode = configs.Aggregate("", (current, config) => current + CreatePortMethod(config));
        var subscribeMethodCode = varConfigs.Aggregate("", (current, config) => current + CreateVariableSubscribeMethod(config));
        var valuesChangeCode = varConfigs.Aggregate("", (current, config) => current + CreateValuesChangeMethod(config));
        var onDestroyCode = varConfigs.Aggregate("", (current, config) => current + CreateVariableDesubscribeMethod(config));
        var hideAndShowMethodCode = varConfigs.Aggregate("", (current, config) => current + CreateHideAndShowMethod(config));
        var variableConfigCode= varConfigs.Aggregate("", (current, config) => current + CreateVariableConfigCode(config));

        var classDefinition = string.Format(classTemplate, className, automaticVariablesCode, nodeTypeString,
            automaticFieldConfigurationCode, portsCode, subscribeMethodCode, valuesChangeCode, onDestroyCode,
            className.Replace("View", ""), hideAndShowMethodCode, variableConfigCode);

        File.WriteAllText(path, classDefinition);

        AssetDatabase.Refresh();
    }

    private string CreateVariableField(VariableConfig config)
    {
        var fieldType = GetFieldTypeByVariable(config);
        return $"private {fieldType} _{config.VariableName}Field;\n";
    }

    private string GetFieldTypeByVariable(VariableConfig config)
    {
        var fieldType = config.VariableType switch
        {
            "System.Boolean" => "UnityEngine.UIElements.Toggle",
            "UnityEngine.Color32" => "UnityEditor.UIElements.ColorField",
            "System.Int32" => "UnityEngine.UIElements.IntegerField",
            "System.Float" => "UnityEngine.UIElements.FloatField",
            "System.String" => "UnityEngine.UIElements.TextField",
            "UnityEngine.Vector2" => "UnityEngine.UIElements.Vector2Field",
            "UnityEngine.Vector3" => "UnityEngine.UIElements.Vector4Field",
            "UnityEngine.Vector4" => "UnityEngine.UIElements.Vector3Field",
            _ => "UnityEditor.UIElements.ObjectField"
        };
        
        return fieldType;
    }

    private string CreateFieldConfiguration(VariableConfig config)
    {
        var text = config.VariableType switch
        {
            "System.Boolean" => ToggleFieldConfig(config),
            "UnityEngine.Color32" => ColorFieldConfig(config),
            "System.Int32" => IntegerFieldConfig(config),
            "System.Float" => FloatFieldConfig(config),
            "System.String" => TextFieldConfig(config),
            "UnityEngine.Vector2" => Vector2FieldConfig(config),
            "UnityEngine.Vector3" => Vector3FieldConfig(config),
            "UnityEngine.Vector4" => Vector4FieldConfig(config),
            _ => ObjectFieldConfig(config)
        };

        return text;
    }

    private string ToggleFieldConfig(VariableConfig config)
    {
        var text = @"

        {2} = new {0}
        {{
            label = ""{1}"",
            value = n.{1},
            style =
            {{
                paddingTop = 10,
                paddingLeft = 10
            }}
        }};

        {2}.labelElement.style.minWidth = 60;

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = evt.newValue; }});
        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName, fieldName);
        
        return methodDefinition;
    }

    private string ColorFieldConfig(VariableConfig config)
    {
        var text = @"

        {2} = new {0}
        {{
            style =
            {{
                maxWidth = 100
            }},
            value = n.{1}
        }};

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = evt.newValue; }});
        {2}.value = n.{1};

        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName, fieldName);
        
        return methodDefinition;
    }

    private string IntegerFieldConfig(VariableConfig config)
    {
        var text = @"

        {2} = new {0}
        {{
            style =
            {{
                maxWidth = 100
            }},
            value = n.{1}
        }};

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = evt.newValue; }});
        {2}.value = n.{1};

        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName, fieldName);
        
        return methodDefinition;
    }

    private string FloatFieldConfig(VariableConfig config)
    {
        var text = @"

        {2} = new {0}
        {{
            style =
            {{
                maxWidth = 100
            }},
            value = n.{1}
        }};

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = evt.newValue; }});
        {2}.value = n.{1};

        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName, fieldName);
        
        return methodDefinition;
    }

    private string TextFieldConfig(VariableConfig config)
    { 
        var text = @"

        {2} = new {0}
        {{
            style =
            {{
                fontSize = 12,
                unityFontStyleAndWeight = FontStyle.Bold,
                minWidth = 150,
                maxWidth = 300,
                minHeight = 15,
                maxHeight = 145,
                backgroundColor = new StyleColor(new Color32(30, 30, 30, 255)),
                whiteSpace = WhiteSpace.Normal,
                marginTop = 10,
                marginLeft = 10,
                marginRight = 10,
                marginBottom = 10
            }},
            multiline = true
        }};

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = evt.newValue; }});
        {2}.value = n.{1};

        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName, fieldName);
        
        return methodDefinition;
    }

    private string Vector2FieldConfig(VariableConfig config)
    {
        var text = @"

        {2} = new {0}
        {{
            value = n.{1}
        }};

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = evt.newValue; }});
        {2}.value = n.{1};

        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName, fieldName);
        
        return methodDefinition;
    }

    private string Vector3FieldConfig(VariableConfig config)
    {
        var text = @"

        {2} = new {0}
        {{
            value = n.{1}
        }};

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = evt.newValue; }});
        {2}.value = n.{1};

        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName, fieldName);
        
        return methodDefinition;
    }

    private string Vector4FieldConfig(VariableConfig config)
    {
        var text = @"

        {2} = new {0}
        {{
            value = n.{1}
        }};

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = evt.newValue; }});
        {2}.value = n.{1};

        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName, fieldName);
        
        return methodDefinition;
    }

    private string ObjectFieldConfig(VariableConfig config)
    {
        var text = @"

        {2} = new {0}
        {{
            objectType = typeof({3}),
            value = n.{1}
        }};

        {2}.RegisterValueChangedCallback(evt => {{ n.{1} = ({3})evt.newValue; }});
        {2}.value = n.{1};

        mainContainer.Add({2});";

        var fieldName = $"_{config.VariableName}Field";
        var methodDefinition =
            string.Format(text, GetFieldTypeByVariable(config), config.VariableName,
                fieldName, config.VariableType);
        
        return methodDefinition;
    }

    private string CreatePortMethod(PortConfig config)
    {
        var portMethodTemplate = @"
        CreatePort(""{0}"", {1}, Orientation.Horizontal, {2}, {3}, typeof({4}));";

        var container = config.IsInput ? "inputContainer" : "outputContainer";
        var direction = config.IsInput ? "Direction.Input" : "Direction.Output";
        var capacity = config.Capacity == Port.Capacity.Single ? "Port.Capacity.Single" : "Port.Capacity.Multi";
        var type = config.PortType == "System.Float" ? "float" : config.PortType;
        
        var portMethod = string.Format(portMethodTemplate, config.PortName, container, direction, capacity, type);

        return portMethod;
    }

    private string CreateVariableSubscribeMethod(VariableConfig config)
    {
        var text = @"
        SuscribeActionToPort(""{0}"", Hide{1}Field, Show{1}Field);";
        return string.Format(text, config.DependandPortName == "None" ? "" : config.DependandPortName,
            config.VariableName);
    }

    private string CreateValuesChangeMethod(VariableConfig config)
    {
        return $"if(node != null) _{config.VariableName}Field?.SetValueWithoutNotify(n.{config.VariableName});\n";
    }

    private string CreateVariableDesubscribeMethod(VariableConfig config)
    {
        var text = @"
        DesuscribeActionToPort(""{0}"", Hide{1}Field, Show{1}Field);";
        return string.Format(text, config.DependandPortName == "None" ? "" : config.DependandPortName,
            config.VariableName);
    }

    private string CreateHideAndShowMethod(VariableConfig config)
    {
        var text = @"
        private void Hide{0}Field(Port obj, Edge edge)
        {{
            {1}.style.display = DisplayStyle.None;
        }}
        private void Show{0}Field(Port obj, Edge edge)
        {{
            {1}.style.display = DisplayStyle.Flex;
        }}

        ";

        var varName = $"_{config.VariableName}Field";
        
        return string.Format(text, config.VariableName, varName);
    }
    
    private string CreateVariableConfigCode(VariableConfig config)
    {
        var text = @"
        new VariableConfig()
        {{
            VariableName = ""{0}"",
            VariableType = ""{1}"",
            DependandPortName = ""{2}""
        }},
        ";
        
        return string.Format(text, config.VariableName, config.VariableType, config.DependandPortName);
    }
    
    
    private void CreateNodeClass(string className)
    {
        var path = Application.dataPath + "/Scripts/DialogueSystem/Runtime/Nodes/Custom/" + className + ".cs";
        var exists = File.Exists(path);

        if (!exists)
        {
            CreateNewNodeClass(className);
            return;
        }

        var variableText = variableConfigs.Aggregate("", (current, variable) => current + SetVariableText(variable));

        InsertText(path, variableText, "Automatic Variables");

        RemoveUnusedNodeConnections(className);

        AssetDatabase.Refresh();
    }

    private void RemoveUnusedNodeConnections(string className)
    {
        var databases = FindAllDatabases();
        foreach (var database in databases)
        {
            foreach (var dialogue in database.dialogues)
            {
                foreach (var node in dialogue.nodes)
                {
                    if (node.GetType().ToString() != className) continue;

                    var elementsToRemove = new List<Connection>();
                    foreach (var port in node.ports)
                    {
                        if (port is SingleConnection singleConnection)
                        {
                            if (portConfigs.Exists(config => config.PortName == singleConnection.port.portName))
                                continue;

                            elementsToRemove.Add(singleConnection);
                        }
                        else if (port is MultiConnection multiConnection)
                        {
                            if (portConfigs.Exists(config => config.PortName == multiConnection.sharedPort.portName))
                                continue;

                            elementsToRemove.Add(multiConnection);
                        }
                    }

                    foreach (var elemToRemove in elementsToRemove)
                    {
                        //node.ports.Remove(elemToRemove);
                    }

                    foreach (var config in portConfigs)
                    {
                        if (!node.ports.ToList().Exists(connection =>
                            {
                                var exists = true;
                                if (connection is SingleConnection singleConnection)
                                {
                                    if (singleConnection.port.portName != config.PortName) exists = false;
                                }
                                else if (connection is MultiConnection multiConnection)
                                {
                                    if (multiConnection.sharedPort.portName != config.PortName) exists = false;
                                }

                                return exists;
                            }))
                        {
                            var type = AppDomain.CurrentDomain.GetAssemblies()
                                .SelectMany(a => a.GetTypes())
                                .FirstOrDefault(t => t.FullName == config.PortType);
                            
                            var port = CustomPort.InstantiatePort<Edge>(Orientation.Horizontal,
                                config.IsInput ? Direction.Input : Direction.Output, config.Capacity, type);
                            
                            port.SetColorByType();
                            port.portName = config.PortName;

                            node.SetupConnections(new List<Port>
                            {
                                port
                            }, true);
                        }
                    }
                }
            }
        }
    }
    
    public List<DialogueDatabase> FindAllDatabases()
    {
        // Crea una lista para guardar los resultados
        List<DialogueDatabase> databases = new List<DialogueDatabase>();
        
        // Usa AssetDatabase.FindAssets para buscar todos los assets del tipo DialogueDatabase
        string[] guids = AssetDatabase.FindAssets("t:DialogueDatabase");
        
        // Itera sobre los GUIDs
        foreach (string guid in guids)
        {
            // Usa AssetDatabase.GUIDToAssetPath para convertir el GUID en una ruta de archivo
            string path = AssetDatabase.GUIDToAssetPath(guid);
            
            // Usa AssetDatabase.LoadAssetAtPath para cargar el asset
            DialogueDatabase db = AssetDatabase.LoadAssetAtPath<DialogueDatabase>(path);
            
            // Añade el asset a la lista
            if (db != null)
            {
                databases.Add(db);
            }
        }

        // Devuelve la lista de bases de datos de diálogos
        return databases;
    }

    private string SetVariableText(VariableConfig variable)
    {
        if (variable.VariableType == null) return "";
        
        if(variable.VariableType == "System.Float") 
            return $"public float {variable.VariableName};\n";
            
        return $"public {variable.VariableType} {variable.VariableName};\n";
    }
    
    public void InsertText(string filePath, string text, string regionName)
    {
        string tempFile = Path.GetTempFileName();
        bool isRegionStart = false;
        bool isRegionEnd = false;

        using (StreamReader reader = new StreamReader(filePath))
        using (StreamWriter writer = new StreamWriter(tempFile))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Trim() == "#region " + regionName)
                {
                    isRegionStart = true;
                    writer.WriteLine(line);
                    continue;
                }

                if (isRegionStart && line.Trim() == "#endregion")
                {
                    writer.WriteLine("    " + text); // Indentation added for aesthetics
                    isRegionEnd = true;
                }

                if (!isRegionStart || isRegionEnd)
                {
                    writer.WriteLine(line);
                }

                if (isRegionEnd)
                {
                    isRegionStart = false;
                    isRegionEnd = false;
                }
            }
        }

        File.Delete(filePath);
        File.Move(tempFile, filePath);
    }

    private void CreateNewNodeClass(string className)
    {
        var classTemplate = @"
using Dialogue_System.Nodes;

public class {0} : Node
{{
    #region Automatic Variables

    {1}

    #endregion
        
        
    protected override void OnStart()
    {{
        throw new System.NotImplementedException();
    }}

    protected override void OnStop()
    {{
        throw new System.NotImplementedException();
    }}

    protected override DState OnUpdate()
    {{
        throw new System.NotImplementedException();
    }}
}}";


        var variableText = variableConfigs.Aggregate("", (current, variable) => current + SetVariableText(variable));
        var classDefinition = string.Format(classTemplate, className, variableText);
        File.WriteAllText(Application.dataPath + "/Scripts/DialogueSystem/Runtime/Nodes/Custom/" + className + ".cs", classDefinition);

        RemoveUnusedNodeConnections(className);
        AssetDatabase.Refresh();
    }
    
    public static string GetTypeFromPort(PortType valueType)
    {
        return valueType switch
        {
            PortType.Bool => "bool",
            PortType.Color32 => "Color32",
            PortType.Int => "int",
            PortType.Float => "float",
            PortType.String => "string",
            PortType.Vector2 => "Vector4",
            PortType.Flow => "Flow",
            PortType.Character => "Character",
            PortType.DialogueEvent => "DialogueEvent",
            PortType.Vector3 => "Vector2",
            PortType.Vector4 => "Vector4",
            _ => null
        };
    }
}

public class VariableConfig
{
    public string VariableName = "NewVariable";
    public string VariableType;
    public string DependandPortName;
}

public class PortConfig
{
    public string PortName = "NewPort";
    public string PortType = "";
    public bool IsInput = true;
    public Port.Capacity Capacity = Port.Capacity.Single;
}