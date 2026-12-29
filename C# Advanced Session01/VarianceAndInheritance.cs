namespace C__Advanced_Session01
{
    public interface IProducer<out T>
    {
        T Produce();
    }

    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class Counter<T>
    {
        public static int Count { get; set; }
    }

    public class IntContainer : Container<int> { }

    public class CustomContainer<T> : Container<T> { }

    public class TaggedContainer<T, TTag> : Container<T>
    {
        public TTag Tag { get; set; }
    }
}