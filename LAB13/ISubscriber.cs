namespace LAB13
{
    public interface ISubscriber
    {
        string Name { get; }

        void Update(string message);
    }
}