namespace Builder
{
    public class EmailMessage
    {
        public string To { get; set; }
        public string From { get; set; }
        public string Cc { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public bool IsHtml { get; set; }

        // Giấu constructor đi
        internal EmailMessage() { } 

        public void Send() => Console.WriteLine($"Đang gửi email tới {To} với tiêu đề '{Subject}'...");
    }

    public class EmailBuilder
    {
        private readonly EmailMessage _email;

        public EmailBuilder()
        {
            _email = new EmailMessage();
        }

        public EmailBuilder SetFrom(string from)
        {
            _email.From = from;
            return this;
        }

        public EmailBuilder SetTo(string to)
        {
            _email.To = to;
            return this;
        }

        public EmailBuilder AddCc(string cc)
        {
            _email.Cc = cc;
            return this;
        }

        public EmailBuilder WithSubject(string subject)
        {
            _email.Subject = subject;
            return this;
        }

        public EmailBuilder WithBody(string body, bool isHtml = false)
        {
            _email.Body = body;
            _email.IsHtml = isHtml;
            return this;
        }

        public EmailMessage Build()
        {
            if (string.IsNullOrEmpty(_email.To))
            {
                throw new Exception("Email bắt buộc phải có người nhận!");
            }
            
            return _email;
        }
    }

    class Program
    {
        static void Main()
        {
            EmailMessage myEmail = new EmailBuilder()
                .SetFrom("system@myapp.com")
                .SetTo("boss@company.com")
                .WithSubject("Báo cáo hệ thống định kỳ")
                .WithBody("<h1>Tất cả đều ổn!</h1>", isHtml: true)
                .Build();
                // Không cần gọi tất cả thuộc tính
            myEmail.Send();
        }
    }


}