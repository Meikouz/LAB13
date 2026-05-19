namespace LAB13
{
    public interface IStorePublisher
    {
        void Subscribe(ISubscriber subscriber);

        void Unsubscribe(ISubscriber subscriber);

        void Notify(string message);
    }
}