namespace MessageSender
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Какой тип уведомлений использовать? (email/sms)");
            string type = Console.ReadLine();
            if (type == "email")
            {
                EmailNotificationFactory email = new EmailNotificationFactory();
                email.CreateSender().Send("Здравствуйте");
            }
            else if (type == "sms")
            {
                SmsNotificationFactory sms = new SmsNotificationFactory();
                sms.CreateSender().Send("Здравствуйте");
            }
        }
    }
}