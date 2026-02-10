using UnityEngine;
using UnityEngine.UIElements;

namespace Dialogue_System.Editor.Windows
{
    public class InspectorView : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<InspectorView, UxmlTraits>{}

        private UnityEditor.Editor _editor;
        
        public InspectorView()
        {
        }

        //Actualizar inspector
        public void UpdateSelection(Object obj)
        {
            if(childCount > 1) RemoveAt(0);
            
            Object.DestroyImmediate(_editor);
            _editor = UnityEditor.Editor.CreateEditor(obj);
            var container = new IMGUIContainer(() =>
            {
                if (_editor.target)
                {
                    _editor.OnInspectorGUI();
                }
            });
            Insert(0, container);
        }
    }
}