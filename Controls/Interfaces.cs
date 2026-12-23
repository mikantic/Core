using System;
using UnityEngine.InputSystem;

namespace Core.Controls
{
    public interface IBegin
    {
        public void Begin();
        public void Begin<T>(T _) => Begin();
    }

    public interface IEnd
    {
        public void End();
        public void End<T>(T _) => End();
    }

    public interface IRead<T>
    {
        public Func<T> ReadValue { get; set; } 
    }

    public static class ControlExtensions
    {
        public static void Unlink<T>(this IRead<T> reader)
        {
            reader.ReadValue = null;
        }

        public static void Link<T>(this IRead<T> reader, Func<T> getter)
        {
            reader.ReadValue = getter;
        }

        public static void Link<T1, T2>(this IRead<T2> reader, Func<T1, T2> adapt, Func<T1> getter)
        {
            reader.Link(() => adapt(getter()));
        }

        public static void Link<T>(this IRead<T> reader, InputAction inputAction) where T : struct
        {
            reader.Link(inputAction.ReadValue<T>);
        }

        public static void Link<T1, T2>(this IRead<T2> reader, Func<T1, T2> adapt, InputAction inputAction) where T1 : struct
        {
            reader.Link(adapt, inputAction.ReadValue<T1>);
        }

        public static void Link<T>(this T controller, InputAction inputAction) where T : IControl
        {
            inputAction.performed += controller.Begin;
            inputAction.canceled += controller.End;
        }    

        public static void Unlink<T>(this T controller, InputAction inputAction) where T : IControl
        {
            inputAction.performed -= controller.Begin;
            inputAction.canceled -= controller.End;
        }      
    }
}