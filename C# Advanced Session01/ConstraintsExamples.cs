using System;

namespace C__Advanced_Session01
{
    public class ValueHolder<T> where T : struct
    {
        public T Value { get; set; }

        public ValueHolder(T value)
        {
            Value = value;
        }
    }

    public class ReferenceHolder<T> where T : class
    {
        public T Data { get; set; }

        public bool IsNull()
        {
            return Data == null;
        }
    }

    public class Factory<T> where T : new()
    {
        public T CreateInstance()
        {
            return new T();
        }
    }

    public interface IEntity
    {
        int Id { get; set; }
    }

    public class EntityPrinter<T> where T : IEntity
    {
        public void PrintId(T item)
        {
            Console.WriteLine($"ID: {item.Id}");
        }
    }

    public class Animal
    {
        public string Name { get; set; }
    }

    public class AnimalShelter<T> where T : Animal
    {
        public void ShowName(T animal)
        {
            Console.WriteLine(animal.Name);
        }
    }

    public class ServiceManager<T> where T : Animal, IComparable<T>, new()
    {
        public T CreateAndCompare(T other)
        {
            T newItem = new T();
            return newItem.CompareTo(other) >= 0 ? newItem : other;
        }
    }
}