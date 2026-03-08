namespace MessageSender;

public class EmailNotificationFactory : NotificationServiceFactory
{
    override public IMessageSender CreateSender()
    {
        return new EmailSender();
    }

    public EmailNotificationFactory()
    {
        Console.WriteLine("\nСоздана фабрика для Email.");
    }
}