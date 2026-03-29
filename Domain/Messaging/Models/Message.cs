namespace Domain.Messaging.Models
{
    public class Message<T>
    {
        public string To { get; private set; }
        public string Subject { get; private set; }
        public string Body { get; private set; }
        public T? Data { get; private set; }

        public Message(string to, string subject, string body, T? data = default)
        {
            To = to;
            Subject = subject;
            Body = body;
            Data = data;
        }
    }

    public class Message : Message<object>
    {
        public Message(string to, string subject, string body)
            : base(to, subject, body, null) { }
    }
}
