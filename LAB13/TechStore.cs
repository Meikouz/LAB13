using System;
using System.Collections.Generic;

namespace LAB13
{
    public class TechStore : IStorePublisher
    {
        private readonly List<ISubscriber> _subscribers;

        public string StoreName { get; private set; }

        public IReadOnlyList<ISubscriber> Subscribers
        {
            get { return _subscribers.AsReadOnly(); }
        }

        public event Action<ISubscriber, string> MessageSent;

        public TechStore(string storeName)
        {
            StoreName = storeName;
            _subscribers = new List<ISubscriber>();
        }

        public void Subscribe(ISubscriber subscriber)
        {
            if (!_subscribers.Contains(subscriber))
            {
                _subscribers.Add(subscriber);
            }
        }

        public void Unsubscribe(ISubscriber subscriber)
        {
            if (_subscribers.Contains(subscriber))
            {
                _subscribers.Remove(subscriber);
            }
        }

        public void Notify(string message)
        {
            foreach (ISubscriber subscriber in _subscribers)
            {
                subscriber.Update(message);

                if (MessageSent != null)
                {
                    MessageSent(subscriber, message);
                }
            }
        }
    }
}