namespace Bridge
{
    //implementer
    public interface IMessageSender
    {
        void SendMessage(string title, string body);
    }

    //Concrete implementer cho email
    public class EmailSender : IMessageSender
    {
        public void SendMessage(string title, string body)
        {
            Console.WriteLine($"[EMAIL] Tiêu đề: {title} | Nội dung: {body}");
        }
    }
    //Concrete implementer cho sms
    public class SmsSender : IMessageSender
    {
        public void SendMessage(string title, string body)
        {
            Console.WriteLine($"[SMS] Tiêu đề: {title} | Nội dung: {body}");
        }
    }

    //Abstraction
    public abstract class Notification
    {
        // Composition
        protected readonly IMessageSender _sender;

        // Inject qua constructor
        protected Notification(IMessageSender sender)
        {
            _sender = sender;
        }

        // Phương thức trừu tượng để các class con tự định nghĩa logic
        public abstract void Send();
    }

    //Refined Abstraction
    public class NormalNotification : Notification
    {
        public NormalNotification(IMessageSender sender) : base(sender) { }

        public override void Send()
        {
            _sender.SendMessage("Tin nhắn thường", "Thông báo...");
        }
    }

    //Refined Abstraction
    public class UrgentNotification : Notification
    {
        public UrgentNotification(IMessageSender sender) : base(sender) { }

        public override void Send()
        {
            _sender.SendMessage("CẢNH BÁO KHẨN CẤP","thông báo...");
        }
    }

    class Program
    {
        static void Main()
        {
            IMessageSender emailSender = new EmailSender();
            IMessageSender smsSender = new SmsSender();
            
            Notification notif1 = new NormalNotification(emailSender);
            notif1.Send();

            Notification notif2 = new UrgentNotification(smsSender);
            notif2.Send();
        }
    }
}