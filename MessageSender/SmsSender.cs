namespace MessageSender;

public class SmsSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Отправка сообщения по SMS: '{message}'");
    }
}