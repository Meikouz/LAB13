using System.Collections.Generic;

namespace LAB13
{
    public class Customer : ISubscriber
    {
        public string Name { get; private set; }

        public List<string> ReceivedMessages { get; private set; }

        public Customer(string name)
        {
            Name = name;
            ReceivedMessages = new List<string>();
        }

        public void Update(string message)
        {
            ReceivedMessages.Add(message);
        }

        public override string ToString()
        {
            return Name;
        }
    }
}