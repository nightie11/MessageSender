namespace MessageSender;

public class SmsNotificationFactory : NotificationServiceFactory
{
    override public IMessageSender CreateSender()
    {
        return new SmsSender();
    }
    
    public SmsNotificationFactory()
    {
        Console.WriteLine("\nСоздана фабрика для SMS.");
    }
}