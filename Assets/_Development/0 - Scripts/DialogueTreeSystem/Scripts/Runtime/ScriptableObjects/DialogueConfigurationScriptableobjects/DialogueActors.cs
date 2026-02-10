using UnityEngine;
using System.Linq;
using Sirenix.OdinInspector;
using System.Collections.Generic;

#if UNITY_EDITOR
using DialogueSystem.Utils;
using UnityEditor;
#endif

namespace Dialogue_System
{
    [HideMonoScript]
    public class DialogueActors : ScriptableObject
    {
        [HideInInspector]
        public DialogueDatabase database;

#if UNITY_EDITOR
        [OnValueChanged(nameof(CheckRemove))]
#endif
        [TableList(AlwaysExpanded = true, DrawScrollView = true, HideToolbar = true)]
        public List<Character> characters = new();

        #region Editor

        
#if UNITY_EDITOR
        public void CheckRemove()
        {
            var allCharacters = DialogueUtils.GetSubObjectOfType<Character>(database);

            foreach (var character in allCharacters)
            {
                if (characters.Contains(character)) continue;
                
                characters.Remove(character);
                AssetDatabase.RemoveObjectFromAsset(character);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }
        
        public void AddActor()
        {
            var idList = characters.Select(character => character.ID).ToList();
            var newCharacter = CreateInstance<Character>();

            var id = characters.Count <= 0 ? 0 : DialogueUtils.NextInt(idList);
            
            newCharacter.name = "New Actor_" + id;
            newCharacter.Name = newCharacter.name;
            newCharacter.ID = id;

            characters.Add(newCharacter);

            AssetDatabase.AddObjectToAsset(newCharacter, this);
            //newCharacter.hideFlags = HideFlags.HideInHierarchy;
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
#endif

        #endregion
    }
}