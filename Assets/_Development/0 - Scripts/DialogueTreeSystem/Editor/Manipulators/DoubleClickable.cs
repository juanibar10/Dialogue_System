using System;
using UnityEngine.UIElements;

namespace Dialogue_System.Editor.Manipulators
{
    public class DoubleClickable : MouseManipulator
    {
        private Action<MouseDownEvent> _handler;
        
        public DoubleClickable(Action<MouseDownEvent> handler)
        {
            _handler = handler;
            
            
            activators.Add(new ManipulatorActivationFilter
            {
                button = MouseButton.LeftMouse
            });
        }
        
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback(new EventCallback<MouseDownEvent>(OnMouseDown));
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback(new EventCallback<MouseDownEvent>(OnMouseDown));
        }

        //Detectar doble click sobre el elemento
        private void OnMouseDown(MouseDownEvent evt)
        {
            if (evt.clickCount == 2)
            {
                //Seleccionar el elemento
                target.CaptureMouse();
                
                //Llamar a la accion con la información actual
                _handler(evt);
                
                //Deseleccionar el elemento
                target.ReleaseMouse();
            
                //Para hacer el evento una vez
                evt.StopPropagation();
            }
        }
    }
}