using System;
using System.Collections.Generic;
using System.Linq;
using DialogueSystem.ScriptableObjects;
using Sirenix.OdinInspector;
using UnityEngine;

#if UNITY_EDITOR
using DialogueSystem.Utils;
using UnityEditor;
#endif

namespace Dialogue_System
{
    public enum VariableType
    {
        Boolean,
        Color,
        Number,
        String,
        Vector
    }
    
    [HideMonoScript]
    public class DialogueVariables : ScriptableObject
    {
        [HideInInspector]
        public DialogueDatabase database;

#if UNITY_EDITOR
        [OnValueChanged(nameof(CheckRemove))]
#endif
        [TableList(AlwaysExpanded = true, DrawScrollView = true, HideToolbar = true)]
        public List<Variable> variables = new();

        #region Editor
        
#if UNITY_EDITOR
        public void CheckRemove()
        {
            var allVariables = DialogueUtils.GetSubObjectOfType<DataScriptable>(database, true);
            
            foreach (var variable in allVariables)
            {
                if (ContainsVariable(variable)) continue;

                RemoveVariable(variable);
                AssetDatabase.RemoveObjectFromAsset(variable);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }
        private bool ContainsVariable(DataScriptable scriptable)
        {
            return variables.Any(variable => variable.data == scriptable);
        }
        private void RemoveVariable(DataScriptable scriptable)
        {
            foreach (var variable in variables)
            {
                if (variable.data != scriptable) continue;

                variables.Remove(variable);
                return;
            }
        }
        public void AddVariable()
        {
            var idList = variables.Select(variable => variable.data.ID).ToList();

            var newVariable = CreateInstance<BooleanData>();
            

            var id = variables.Count <= 0 ? 0 : DialogueUtils.NextInt(idList);
            
            newVariable.name = "New Variable_" + id;
            newVariable.Name = newVariable.name;
            newVariable.ID = id;

            var variable = new Variable
            {
                data = newVariable,
                type = VariableType.Boolean,
                variables = this
            };

            variables.Add(variable);

            AssetDatabase.AddObjectToAsset(newVariable, this);
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
#endif

        #endregion
    }
    
    [Serializable]
    public struct Variable
    {
        [HideInInspector] public DialogueVariables variables;
        
        [InlineEditor(InlineEditorObjectFieldModes.CompletelyHidden)]
        public DataScriptable data;

        [TableColumnWidth(5)]
#if UNITY_EDITOR
        [OnValueChanged(nameof(ChangeType))]
#endif
        public VariableType type;

        #region Editor

        
#if UNITY_EDITOR
        public void ChangeType()
        {
            DataScriptable newScriptable = type switch
            {
                VariableType.Boolean => ScriptableObject.CreateInstance<BooleanData>(),
                VariableType.Color => ScriptableObject.CreateInstance<ColorData>(),
                VariableType.Number => ScriptableObject.CreateInstance<FloatData>(),
                VariableType.String => ScriptableObject.CreateInstance<StringData>(),
                VariableType.Vector => ScriptableObject.CreateInstance<Vector3Data>(),
                _ => null
            };

            newScriptable.ID = data.ID;
            newScriptable.name = data.Name;
            newScriptable.Name = data.Name;

            AssetDatabase.RemoveObjectFromAsset(data);
            AssetDatabase.AddObjectToAsset(newScriptable, variables.database);

            data = newScriptable;
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = newScriptable;
        }
#endif

        #endregion
        
    }
}