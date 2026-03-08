namespace MessageSender;

public class EmailSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Отправка сообщения по EMail: '{message}'");
    }
}