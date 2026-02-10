using System;

namespace Dialogue_System.Nodes.Input.Basic
{
    public enum TimeValues
    {
        Time,
        DeltaTime,
        FixedDeltaTime,
        SmoothDeltaTime
    }
    
    public class TimeNode : ValueNode
    {
        public TimeValues timeValues;
        
        public override T ReturnValue<T>()
        {
            return timeValues switch
            {
                TimeValues.Time => (T)Convert.ChangeType(UnityEngine.Time.time, typeof(T)),
                TimeValues.DeltaTime => (T)Convert.ChangeType(UnityEngine.Time.deltaTime, typeof(T)),
                TimeValues.FixedDeltaTime => (T)Convert.ChangeType(UnityEngine.Time.fixedDeltaTime, typeof(T)),
                TimeValues.SmoothDeltaTime => (T)Convert.ChangeType(UnityEngine.Time.smoothDeltaTime, typeof(T)),
                _ => (T)Convert.ChangeType(0, typeof(T))
            };
        }
        
        public override bool IsDefault()
        {
            var returnValue = ReturnValue<float>();
            return returnValue == default;
        }
        
        protected override void CloneNode(Node node)
        {
            var n = node as TimeNode;
            if (n == null) return;

            timeValues = n.timeValues;
        }
    }
}