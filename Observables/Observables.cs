#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public interface IObservableValue<T>
    {
        public T? Value { get; set; }
        public event Action<T?>? OnValueChanged;
        public void SetValue(T? value);
    }

    [Serializable] public class ObservableValue<T> : IObservableValue<T>
    {
        [SerializeField] private T? value; 
        public T? Value
        {
            get => value;
            set => SetValue(value);
        }

        public void SetValue(T? value)
        {
            if (Equals(this.value, value)) return;
            this.value = value;
            OnValueChanged?.Invoke(value);
        }

        public event Action<T?>? OnValueChanged;

        public static implicit operator T?(ObservableValue<T> observableValue) => observableValue.value;

        public ObservableValue(T? value)
        {
            this.value = value;
        }
    }


    public interface IObservableList<T>
    {
        public IReadOnlyList<T?> Values { get; }
        public event Action<T?, int>? OnValueAdded;
        public event Action<T?, int>? OnValueModified;
        public event Action<int>? OnValueRemoved;
        public void Add(T? value);
        public void Remove(int index);
        public void Set(T? value, int index);

    }

    [Serializable] public class ObservableList<T> : IObservableList<T>
    {
        [SerializeField] private List<T?> values;
        public IReadOnlyList<T?> Values => values;
        public event Action<T?, int>? OnValueAdded;
        public event Action<T?, int>? OnValueModified;
        public event Action<int>? OnValueRemoved;

        public void Add(T? value)
        {
            values.Add(value);
            OnValueAdded?.Invoke(value, Count - 1);
        }

        public void Set(T? value, int index)
        {
            if (index < 0 || Count <= index) return;
            if (Equals(values[index], value)) return;

            values[index] = value;
            OnValueModified?.Invoke(value, index);
        }

        public void Remove(int index)
        {
            if (Count >= index) return;

            values.RemoveAt(index);
            OnValueRemoved?.Invoke(index);
        }

        public T? this[int index]
        {
            get => values[index];
            set => Set(value, index);
        }

        public ObservableList(List<T?>? values = null)
        {
            this.values = values ?? new();
        }

        public int Count => values.Count;

        public static implicit operator List<T?>(ObservableList<T> observableList) => observableList.values;
    }



    public interface IObservableDictionary<K, T>
    {
        public IReadOnlyDictionary<K, T?> Pairs { get; } 

        public event Action<K, T?>? OnPairAdded;
        public event Action<K, T?>? OnValueModified;
        public event Action<K>? OnKeyRemoved;

        public void Add(K key, T? value);
        public void Set(K key, T? value);
        public void Remove(K key);

    }

    [Serializable] public class ObservableDictionary<K, T> : IObservableDictionary<K, T>
    {
        [SerializeField] private Dictionary<K, T?> pairs;
        public IReadOnlyDictionary<K, T?> Pairs => pairs;

        public event Action<K, T?>? OnPairAdded;
        public event Action<K, T?>? OnValueModified;
        public event Action<K>? OnKeyRemoved;

        public void Add(K key, T? value)
        {
            if (ContainsKey(key))
            {
                Set(key, value);
                return;
            }

            pairs.Add(key, value);
            OnPairAdded?.Invoke(key, value);
        }
        public void Set(K key, T? value)
        {
            if (!ContainsKey(key))
            {
                Add(key, value);
                return;  
            } 

            if (Equals(pairs[key], value)) return;

            pairs[key] = value;
            OnValueModified?.Invoke(key, value);
        }
        public void Remove(K key)
        {
            if (!ContainsKey(key)) return;

            pairs.Remove(key);
            OnKeyRemoved?.Invoke(key);
        }

        public bool TryGet(K key, out T? value) => pairs.TryGetValue(key, out value);
        public bool ContainsKey(K key) => pairs.ContainsKey(key);
        public int Count => pairs.Count;

        public ObservableDictionary(IEnumerable<KeyValuePair<K, T?>>? pairs = null)
        {
            this.pairs = new Dictionary<K, T?>(pairs) ?? new();
        }
    }
}
#nullable disable