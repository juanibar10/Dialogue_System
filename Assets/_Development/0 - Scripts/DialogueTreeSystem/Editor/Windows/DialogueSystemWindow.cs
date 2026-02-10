using System.Collections.Generic;
using System.Linq;
using Dialogue_System;
using Dialogue_System.Editor.Windows;
using DialogueSystem.Editor.NodeViews;
using DialogueSystem.Utils;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.UIElements;

//Ventana de editor del sistema de dialogos
public class DialogueSystemWindow : EditorWindow
{
    public static DialogueSystemWindow instance;
    public VisualElement rootVisual;
    private ObjectField _databaseField;
    
    private EnumField _gameLanguageField;
    private GameLanguage _gameLanguage;

    //GraphView
    private DialogueView _dialogueView;

    //Boton del minimapa
    private ToolbarToggle _minimapToggleButton;
    private ToolbarToggle _blackboardToggleButton;
    private ToolbarButton _addDialogue;
    private ToolbarButton _deleteDialogue;
    
    //Desplegable menu
    private ToolbarMenu _searchMenu;

    private TextField _dialogueTitle;

    private static DialogueDatabase _TempDatabase;
    public DialogueDatabase database;
    
    public DialogueContainer container;

    private ToolbarButton _subdialogueButton;
    
    [SerializeField]
    private DialogueStackAsset _stackAsset;
    
    public Stack<DialogueContainer> dialogueStack = new();


    [MenuItem("Window/Dialogue System")]
    public static void OpenWindow()
    {
        var window = GetWindow<DialogueSystemWindow>();
        RepaintWindow(window);
    }

    
    public static void RepaintWindow(DialogueSystemWindow window)
    { 
        if (_TempDatabase != null)
        {
            window.database = _TempDatabase;
            window.container = _TempDatabase.activeDialogue;
            window.titleContent = new GUIContent(window.database.name);
        }
        else window.database = null;

        if (window._dialogueView != null) Undo.undoRedoPerformed -= window._dialogueView.OnUndoRedo;
        
        //window.Repaint();
        instance = window;
        window.CreateGUI();
    }
    
    [OnOpenAsset] //Callback al hacer doble click en un asset
    public static bool OnOpenAsset(int instanceId, int line)
    {
        if (Selection.activeObject is not DialogueDatabase d) return false;
        
        _TempDatabase = d;
        OpenWindow();
        return true;
    }

    private void OnEnable()
    {
        instance = this;
        GetStack();
    }

    private void OnDisable()
    {
        if(_dialogueView != null) Undo.undoRedoPerformed -= _dialogueView.OnUndoRedo;
    }
    
    private void GetStack()
    {
        _stackAsset = AssetDatabase.LoadAssetAtPath<DialogueStackAsset>("Assets/_Development/0 - Scripts/DialogueTreeSystem/Editor/DialogueEditorData/DialogueStackAsset.asset");
        if (_stackAsset == null)
        {
            _stackAsset = CreateInstance<DialogueStackAsset>();
            AssetDatabase.CreateAsset(_stackAsset, "Assets/_Development/0 - Scripts/DialogueTreeSystem/Editor/DialogueEditorData/DialogueStackAsset.asset");
            AssetDatabase.SaveAssets();
        }
        else
        {
            // Reconstruye el Stack a partir del asset
            dialogueStack = new Stack<DialogueContainer>(_stackAsset.dialogueContainers);
        }
    }
    
    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        rootVisual = rootVisualElement;
        rootVisual.Clear();
        
        // Import UXML
        var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Development/0 - Scripts/DialogueTreeSystem/Editor/Windows/DialogueSystemWindow.uxml");
        visualTree.CloneTree(rootVisual);

        // A stylesheet can be added to a VisualElement.
        // The style will be applied to the VisualElement and all of its children.
        var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/_Development/0 - Scripts/DialogueTreeSystem/Editor/Windows/DialogueSystemWindow.uss");
        rootVisual.styleSheets.Add(styleSheet);


        _databaseField = rootVisual.Q<ObjectField>("DatabaseField");
        _databaseField.objectType = typeof(DialogueDatabase);
        
        _gameLanguageField = rootVisual.Q<EnumField>("GameLanguage");
        
        _gameLanguage = LocalizationSystem.GetLanguageScriptable();
        _gameLanguageField.SetValueWithoutNotify(_gameLanguage.language);
        
        if (database == null) database = _TempDatabase;
        if (database != null) _databaseField.SetValueWithoutNotify(database);
        
        _databaseField.RegisterValueChangedCallback(evt =>
        {
            _TempDatabase = (DialogueDatabase)evt.newValue;
            database = _TempDatabase;
            RepaintWindow(this);
        });

        _TempDatabase = (DialogueDatabase)_databaseField.value;
        database = (DialogueDatabase)_databaseField.value;

        if (database == null) return;

        _gameLanguageField.RegisterValueChangedCallback(evt =>
        {
            _gameLanguage.language = (GameLanguages)evt.newValue;
            RepaintWindow(this);
        });
        
        _dialogueTitle = rootVisual.Q<TextField>("DialogueTitle");
        _dialogueTitle.isDelayed = true;
        _dialogueTitle.RegisterValueChangedCallback(evt =>
        {
            if (database == null) return;

            var canUseName = true;
            foreach (var d in database.dialogues)
            {
                if (d.name == evt.newValue) canUseName = false;
            }

            if (canUseName)
            {
                database.activeDialogue.name = evt.newValue;
            }
            else
            {
                Debug.LogError(
                    $"Already exists a dialogue named {'"'}{evt.newValue}{'"'} in {'"'}{database.name}{'"'}.");
                _dialogueTitle.SetValueWithoutNotify(database.activeDialogue.name);
            }
        });
        
        
        _dialogueView = rootVisual.Q<DialogueView>();
        _dialogueView.window = this;
        
        _deleteDialogue = rootVisual.Q<ToolbarButton>("DeleteDialogue");
        _deleteDialogue.style.display = dialogueStack.Count > 0 ? DisplayStyle.None : DisplayStyle.Flex;
        _deleteDialogue.clicked += ShowConfirmationPopup;

        _addDialogue = rootVisual.Q<ToolbarButton>("AddDialogue");
        _addDialogue.style.display = dialogueStack.Count > 0 ? DisplayStyle.None : DisplayStyle.Flex;
        _addDialogue.clicked += CreateDialogue;
        
        if(container != null) container = database.activeDialogue;
        
        if (container == null)
        {
            _dialogueView.contentViewContainer.transform.position = Vector3.zero;
            _dialogueView.contentViewContainer.transform.scale = Vector3.one * 0.25f;
            return;
        }
        
        _dialogueView.contentViewContainer.transform.position = container.lastViewPos;
        _dialogueView.contentViewContainer.transform.scale = container.lastViewZoom;
        Undo.undoRedoPerformed += _dialogueView.OnUndoRedo;

        _subdialogueButton = rootVisual.Query<ToolbarButton>("SubdialogueButton");
        _subdialogueButton.style.display = dialogueStack.Count <= 0 ? DisplayStyle.None : DisplayStyle.Flex;
        _subdialogueButton.clicked += ReturnToParentDialogue;
        
        _dialogueView.onNodeSelected = OnNodeSelectionChanged;
        
        
        _minimapToggleButton = rootVisual.Q<ToolbarToggle>("Minimap");
       
        var value = database.dialogues.Count > 0 && container.showMinimap;
        _minimapToggleButton.SetValueWithoutNotify(value);
        
        _minimapToggleButton.RegisterValueChangedCallback(evt =>
        {
            _dialogueView.ToggleMinimap(evt.newValue);
        });

        _searchMenu = rootVisual.Q<ToolbarMenu>();
        _searchMenu.style.display = dialogueStack.Count > 0 ? DisplayStyle.None : DisplayStyle.Flex;
        _searchMenu.generateVisualContent += UpdateToolbarMenu;
        
        _dialogueTitle.SetValueWithoutNotify(container.name);
        _dialogueView.StartPopulatingView(container, database);
            
        foreach (var node in container.nodes)
        {
            if(node == null) continue;
            EditorUtility.SetDirty(node);
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private void ShowConfirmationPopup()
    {
        var dialogue = database.activeDialogue;

        if (dialogue == null) return;
        
        if (EditorUtility.DisplayDialog("Confirm Delete", 
                "Are you sure you want to delete the dialogue '"+ dialogue.name +"'?", 
                "Yes", "No"))
        {
            DeleteDialogue();
        }
    }
    
    private void DeleteDialogue()
    {
        if (database == null) return;
        
        var actualDialogue = database.activeDialogue;
        if (actualDialogue == null) return;

        for (var i = actualDialogue.nodes.Count - 1; i >= 0; i--)
        {
            var node = actualDialogue.nodes[i];
            DestroyImmediate(node, true);
        }
        
        if (database.dialogues.Contains(actualDialogue)) database.dialogues.Remove(actualDialogue);
        DestroyImmediate(actualDialogue, true);

        EditorUtility.SetDirty(database);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        database.activeDialogue = database.dialogues.Count <= 0 ? null : database.dialogues[0];
        OpenDialogueContainer(database.activeDialogue);
    }

    private void CreateDialogue()
    {
        if (database == null) return;

        var asset = CreateInstance<DialogueContainer>();

        var allIDs = database.dialogues.Select(dialogue => dialogue.ID);

        asset.ID = database.dialogues.Count <= 0 ? 0 : DialogueUtils.NextInt(allIDs);
        asset.name = "New Dialogue_" + asset.ID;

        AssetDatabase.AddObjectToAsset(asset, database);
        
        asset.hideFlags = HideFlags.HideInHierarchy;

        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        EditorGUIUtility.PingObject(asset);
        
        asset.Initialize();

        database.dialogues.Add(asset);
        database.activeDialogue = asset;
        
        OpenDialogueContainer(database.activeDialogue, true);
    }

    private void UpdateToolbarMenu(MeshGenerationContext obj)
    {
        for (int i = 0; i < _searchMenu.menu.MenuItems().Count; i++)
        {
            _searchMenu.menu.RemoveItemAt(0);
        }

        if (database == null) return;

        foreach (var dialogue in database.dialogues)
        {
            if (dialogue == container) continue;
            _searchMenu.menu.AppendAction(dialogue.name, _ => OpenDialogueContainer(dialogue));
        }
    }

    
    public void OpenDialogueContainer(DialogueContainer dialogue, bool ignoreSavePos = false)
    {
        if (dialogue == null)
        {
            RepaintWindow(this);
            return;
        }
        
        if(!ignoreSavePos && _dialogueView != null)
        {
            var d = database.activeDialogue;

            if (d != null)
            {
                d.lastViewZoom = _dialogueView.contentViewContainer.transform.scale;
                d.lastViewPos = _dialogueView.contentViewContainer.transform.position;
            }
        }

        database.activeDialogue = dialogue;

        RepaintWindow(this);

        container = database.activeDialogue;
        if (container == null) return;
        
        _dialogueTitle.value = container.name;
    }
    
    public void OpenSubDialogue(DialogueContainer subDialogue)
    {
        if (container != null)
        {
            dialogueStack.Push(container);
        }

        _stackAsset.dialogueContainers = dialogueStack.ToList();
        EditorUtility.SetDirty(_stackAsset);
        AssetDatabase.SaveAssets();
        
        OpenDialogueContainer(subDialogue);
    }

    public void ReturnToParentDialogue()
    {
        var parentContainer = dialogueStack.Pop();
        
        _stackAsset.dialogueContainers = dialogueStack.ToList();
        EditorUtility.SetDirty(_stackAsset);
        AssetDatabase.SaveAssets();

        if (parentContainer == null) return;
        OpenDialogueContainer(parentContainer);
    }
    
    public static T[] GetAllInstances<T>() where T : ScriptableObject
    {
        var guids = AssetDatabase.FindAssets("t:" + typeof(T).Name); //FindAssets uses tags check documentation for more info
        var a = new T[guids.Length];
        for (var i = 0; i < guids.Length; i++) //probably could get optimized 
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[i]);
            a[i] = AssetDatabase.LoadAssetAtPath<T>(path);
        }

        return a;
    }

    //Actualizar la información del editor dependiendo el nodo seleccionado
    private void OnNodeSelectionChanged(NodeView nodeView)
    {
        Selection.activeObject = nodeView.node;
    }
}