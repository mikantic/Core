// using System;
// using System.Collections.Generic;
// using UnityEngine;
// #nullable enable

// namespace Core.Properties
// {
//     [Serializable]
//     public class Observable<T> : Property<T>
//     {
//         public event Action<T?>? ValueChanged;
//         public Func<T?, T?> ExternalValidate { protected get; set; } = (value) => value;
//         public override T? Value
//         {
//             get => base.Value;
//             set
//             {
//                 value = Validate(value);
//                 if (Equals(_value, value)) return;
//                 base.Value = value;
//                 ValueChanged?.Invoke(_value);
//             }
//         }

//         protected virtual T? Validate(T? value)
//         {
//             return value;
//         }

//         public Observable() : base() { }
//         public Observable(T? value)
//         {
//             Value = value;
//         }
//         public Observable(Func<T?, T?> externalValidate) : this()
//         {
//             ExternalValidate = externalValidate;
//         }
//         public Observable(T? value, Func<T?, T?> externalValidate) : this(value)
//         {
//             ExternalValidate = externalValidate;
//         }
//     }

//     [Serializable]
//     public class ObservableList<T> : PropertyList<T>
//     {
//         public event Action<int, T?>? ItemAdded;
//         public event Action<int, T?>? ItemRemoved;
//         public event Action<int, T?>? ItemModified;

//         public Func<T?, T?> ExternalValidate { protected get; set; } = (value) => value;

//         protected virtual T? Validate(T? value)
//         {
//             return value;
//         }

//         public virtual void Add(T? value)
//         {
//             value = Validate(value);
//             value = ExternalValidate(value);
//             _values.Add(value);
//             ItemAdded?.Invoke(_values.Count - 1, value);
//         }

//         public virtual void Set(int index, T? value)
//         {
//             if (_values.Count <= index)
//             {
//                 Add(value);
//                 return;
//             }
//             value = Validate(value);
//             value = ExternalValidate(value);
//             if (Equals(value, _values[index])) return;
//             base[index] = value;
//             ItemModified?.Invoke(index, value);
//         }

//         public virtual void Remove(int index)
//         {
//             if (_values.Count <= index) return;
//             T? value = _values[index];
//             _values.RemoveAt(index);
//             ItemRemoved?.Invoke(index, value);
//         }

//         public virtual void Remove(T? item)
//         {
//             if (!_values.Contains(item)) return;
//             Remove(_values.IndexOf(item));
//         }

//         public override T? this[int index]
//         {
//             get => base[index];
//             set => Set(index, value);
//         }

//         public ObservableList() : base() { }
//         public ObservableList(List<T?> value) : base(value) { }
//         public ObservableList(Func<T?, T?> externalValidate) : this()
//         {
//             ExternalValidate = externalValidate;
//         }
//         public ObservableList(List<T?> value, Func<T?, T?> externalValidate) : this(value)
//         {
//             ExternalValidate = externalValidate;
//         }
//     }

//     [Serializable]
//     public class ObservableDictionary<TKey, T> : PropertyMap<TKey, T>
//     {
//         public event Action<TKey, T?>? ItemAdded;
//         public event Action<TKey, T?>? ItemRemoved;
//         public event Action<TKey, T?>? ItemModified;

//         public Func<TKey, T?, T?> ExternalValidate { protected get; set; } = (key, value) => value;

//         protected virtual T? Validate(TKey key, T? value)
//         {
//             return value;
//         }

//         public virtual void Add(TKey key, T? value)
//         {
//             value = Validate(key, value);
//             _values.Add(key, value);
//             ItemAdded?.Invoke(key, value);
//         }

//         public virtual void Set(TKey key, T? value)
//         {
//             if (!_values.ContainsKey(key))
//             {
//                 Add(key, value);
//                 return;
//             }
//             value = Validate(key, value);
//             if (Equals(value, _values[key])) return;
//             base[key] = value;
//             ItemModified?.Invoke(key, value);
//         }

//         public virtual void Remove(TKey key)
//         {
//             if (!_values.ContainsKey(key)) return;
//             T? item = _values[key];
//             _values.Remove(key);
//             ItemRemoved?.Invoke(key, item);
//         }

//         public override T? this[TKey key]
//         {
//             get => base[key];
//             set => Set(key, value);
//         }

//         public ObservableMap() : base() { }
//         public ObservableMap(Dictionary<TKey, T?> value) : base(value) { }
//         public ObservableMap(Func<TKey, T?, T?> externalValidate) : this()
//         {
//             ExternalValidate = externalValidate;
//         }
//         public ObservableMap(Dictionary<TKey, T?> value, Func<TKey, T?, T?> externalValidate) : this(value)
//         {
//             ExternalValidate = externalValidate;
//         }
//     }

//     public abstract class Observer<O, T> : MonoBehaviour where O : Observable<T>
//     {
//         public virtual void Link(O observable)
//         {
//             observable.ValueChanged += OnValueChanged;
//             OnValueChanged(observable.Value);
//         }

//         public virtual void Unlink(O observable)
//         {
//             observable.ValueChanged -= OnValueChanged;
//         }

//         protected abstract void OnValueChanged(T? value);
//     }

//     public abstract class CeiledPositiveObserver<T> : Observer<CeiledPositive<T>, T> where T : IComparable
//     {
//         public override void Link(CeiledPositive<T> observable)
//         {
//             observable.Maximum.ValueChanged += OnMaxValueChanged;
//             OnMaxValueChanged(observable.Maximum);
//             base.Link(observable);
//         }

//         public override void Unlink(CeiledPositive<T> observable)
//         {
//             observable.Maximum.ValueChanged -= OnMaxValueChanged;
//             base.Unlink(observable);
//         }

//         protected abstract void OnMaxValueChanged(T? value);
//     }
// }


#nullable enable
using System;
using System.Collections.Generic;
using Core;

namespace Core
{
    public interface IObservableValue<T>
    {
        public T? Value { get; }
        public event Action<T?>? OnValueChanged;
    }

    public class ObservableValue<T> : IObservableValue<T>
    {
        private T? value; 
        public T? Value
        {
            get => value;
            set
            {
                if (Equals(value, value)) return;
                this.value = value;
                OnValueChanged?.Invoke(value);
            }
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

    public class ObservableList<T> : IObservableList<T>
    {
        private readonly List<T?> values;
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
        public IReadOnlyDictionary<K, T> Pairs { get; } 

        public event Action<K, T?>? OnPairAdded;
        public event Action<K, T?>? OnValueModified;
        public event Action<K>? OnKeyRemoved;

        public void Add(K key, T? value);
        public void Set(K key, T? value);
        public void Remove(K key);

    }

    public class ObservableDictionary<K, T>
    {
        private readonly Dictionary<K, T?> collection;
        public IReadOnlyDictionary<K, T?> Collection => collection;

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

            collection.Add(key, value);
            OnPairAdded?.Invoke(key, value);
        }
        public void Set(K key, T? value)
        {
            if (!ContainsKey(key))
            {
                Add(key, value);
                return;  
            } 

            if (Equals(collection[key], value)) return;

            collection[key] = value;
            OnValueModified?.Invoke(key, value);
        }
        public void Remove(K key)
        {
            if (!ContainsKey(key)) return;

            collection.Remove(key);
            OnKeyRemoved?.Invoke(key);
        }

        public bool TryGet(K key, out T? value) => collection.TryGetValue(key, out value);
        public bool ContainsKey(K key) => collection.ContainsKey(key);
        public int Count => collection.Count;

        public ObservableDictionary(IEnumerable<KeyValuePair<K, T?>>? collection = null)
        {
            this.collection = new Dictionary<K, T?>(collection) ?? new();
        }
    }
}
#nullable disable