using System;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DialogueSystem.Utils
{
#if UNITY_EDITOR
    [InitializeOnLoad]
#endif
    public static class DialogueUtils
    {
        static DialogueUtils()
        {
        }

#if UNITY_EDITOR
        public static List<T> GetSubObjectOfType<T>(Object asset, bool isBaseType = false) where T : Object
        {
            var objs = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(asset));
            if (objs.Length <= 0) return null;
            
            var ofType = new List<T>();

            foreach (var o in objs)
            {
                if(isBaseType) { if (o.GetType().BaseType != typeof(T)) continue; }
                else if (o.GetType() != typeof(T)) continue;

                var obj = (T)o;
                ofType.Add(obj);

            }

            return ofType;
        }
        [MenuItem("Tools/Dialogue System/Find Assets")]
        public static void FindAllAssetsOfType()
        {
            var guids = AssetDatabase.FindAssets($"t:{typeof(DialogueVariables)}");

            if (guids.Length <= 0)
            {
                Debug.Log("0 assets found.");
                return;
            }
            
            foreach (var guid in guids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<DialogueVariables>(assetPath);

                if (asset == null)
                {
                    Debug.Log("Null");
                    continue;
                }

                Debug.Log(asset.name);
            }
        }
        
        [MenuItem("Tools/Dialogue System/Clear Undo")]
        public static void ResetUndo()
        {
            Undo.ClearAll();
        }
#endif
        
        
        
        
        public static int NextInt(IEnumerable<int> source)
        {
            int? last = null;
            foreach (var next in source.OrderBy(_ => _))
            {
                if (last.HasValue && last.Value + 1 != next)
                {
                    return last.Value + 1;
                }

                last = next;
            }

            return last.HasValue ? last.Value + 1 : Int32.MaxValue;
        }

    }
}