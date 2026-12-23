using System;
using UnityEngine;

namespace Core.Controls
{
    public abstract class Command : MonoBehaviour, IBegin
    {
        public abstract void Begin();
    }

    public abstract class Command<T> : Command, IRead<T>
    {
        public Func<T> ReadValue { get; set; } = null;
    }

    public abstract class Behavior : Command, IEnd
    {
        protected virtual void Awake() => enabled = false;
        public override void Begin() => enabled = true;
        public virtual void End() => enabled = false;
    }

    public abstract class Behavior<T> : Behavior, IRead<T>
    {
        public Func<T> ReadValue { get; set; } = null;
    }
}