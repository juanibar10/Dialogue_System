using System;

namespace Dialogue_System.Nodes.Input
{
    public abstract class ValueNode : Node
    {
        protected override void OnStart() { }
        protected override void OnStop() { }

        protected override void OnUpdate()
        {
            SetSuccess();
        }

        public virtual T ReturnValue<T>()
        {
            return (T)Convert.ChangeType(0, typeof(T));
        }

        public virtual bool IsDefault()
        {
            return false;
        }
    }
}