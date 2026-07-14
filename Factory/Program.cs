namespace Factory
{
    public interface IPaymentMethod
    {
        void ProcessPayment(decimal amount);
    }

    public class MomoPayment : IPaymentMethod
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Đang xử lý thanh toán {amount} VNĐ qua hệ thống MoMo...");
        }
    }

    public class VNPayPayment : IPaymentMethod
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Đang chuyển hướng sang cổng VNPay để thanh toán {amount} VNĐ...");
        }
    }

    public class PaymentFactory
    {
        public IPaymentMethod CreatePayment(string paymentType)
        {
            switch (paymentType.ToLower())
            {
                case "momo":
                    return new MomoPayment();
                case "vnpay":
                    return new VNPayPayment();
                default:
                    throw new ArgumentException("Loại hình thanh toán không được hỗ trợ.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            string userChoice = "vnpay"; 
            decimal orderTotal = 500000;

            PaymentFactory factory = new PaymentFactory();
            
            // Client hoàn toàn không có chữ "new VNPayPayment()" nào.
            // Nó chỉ giao tiếp qua Interface.
            IPaymentMethod payment = factory.CreatePayment(userChoice);
            payment.ProcessPayment(orderTotal);
        }
    }
}