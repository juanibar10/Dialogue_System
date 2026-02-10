using System;
using UnityEngine;
using System.Collections.Generic;
using Dialogue_System.Nodes;
using DialogueSystem.Nodes.Logic;
using Sirenix.OdinInspector;

namespace Dialogue_System
{
    [HideMonoScript][CreateAssetMenu(fileName = "New Database", menuName = "Dialogue System/Dialogues/Database", order = -1)]
    public class DialogueDatabase : ScriptableObject
    {
        public List<DialogueContainer> dialogues = new();
        public DialogueContainer activeDialogue;

        #region Runtime

        public int GetDialogueIndex(DialogueContainer container)
        {
            if (dialogues == null) return -1;
            if (dialogues.Count <= 0) return -1;

            for (int i = 0; i < dialogues.Count; i++)
            {
                if (dialogues[i] == container) return i;
            }

            return -1;
        }

        #endregion
        
        public static Type GetTypeFromVariable(VariableType valueType)
        {
            return valueType switch
            {
                VariableType.Boolean => typeof(bool),
                VariableType.Color => typeof(Color32),
                VariableType.Number => typeof(float),
                VariableType.String => typeof(string),
                VariableType.Vector => typeof(Vector4),
                _ => null
            };
        }
        public static Type GetTypeFromPort(PortType valueType)
        {
            return valueType switch
            {
                PortType.Bool => typeof(bool),
                PortType.Color32 => typeof(Color32),
                PortType.Int => typeof(int),
                PortType.Float => typeof(float),
                PortType.String => typeof(string),
                PortType.Vector2 => typeof(Vector4),
                PortType.Flow => typeof(Flow),
                PortType.Character => typeof(Character),
                PortType.DialogueEvent => typeof(DialogueEvent),
                PortType.Vector3 => typeof(Vector2),
                PortType.Vector4 => typeof(Vector4),
                _ => null
            };
        }

        public static Type GetTypeFromRandom(RandomType valueType)
        {
            return valueType switch
            {
                RandomType.Boolean => typeof(bool),
                RandomType.Color => typeof(Color32),
                RandomType.Number => typeof(float),
                RandomType.Vector => typeof(Vector4),
                _ => null
            };
        }

        public static VariableType GetVariableFromType(Type valueType)
        {
            if (valueType == typeof(bool))
                return VariableType.Boolean;
            if (valueType == typeof(Color32))
                return VariableType.Color;
            if (valueType == typeof(float) || valueType == typeof(int))
                return VariableType.Number;
            if (valueType == typeof(string))
                return VariableType.String;
            if (valueType == typeof(Vector2))
                return VariableType.Vector;
            if (valueType == typeof(Vector3))
                return VariableType.Vector;
            if (valueType == typeof(Vector4))
                return VariableType.Vector;

            return VariableType.Boolean;
        }

        public static RandomType GetRandomFromType(Type valueType)
        {
            if (valueType == typeof(bool))
                return RandomType.Boolean;
            if (valueType == typeof(Color32))
                return RandomType.Color;
            if (valueType == typeof(float) || valueType == typeof(int))
                return RandomType.Number;
            if (valueType == typeof(Vector2))
                return RandomType.Vector;
            if (valueType == typeof(Vector3))
                return RandomType.Vector;
            if (valueType == typeof(Vector4))
                return RandomType.Vector;

            return RandomType.Boolean;
        }
    }
}
