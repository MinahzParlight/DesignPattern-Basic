namespace Observer
{
    /*
    Mô tả bài toán xử lý đơn hàng
    Khi khác hàng đặt 1 đơn hàng, hệ thống cần làm 3 việc:
    Gửi email thông báo cho khác
    Thông báo cho kho hàng
    Cộng điểm thưởng
    */
    
    public class Order
    {
        public int orderID;
        public string customerName;
    }
    public interface EmailService
    {
        public void SendEmail(Order order)
        {
            //method...
        }
    }

    public interface InventoryService
    {
        public void DeductStock(Order order)
        {
            //method...
        }
    }

    public interface LoyaltyService
    {
        public void AddPoints(Order order)
        {
            //method...
        }
    }

    //Nếu không sử dụng observer pattern
    /*
    public class OrderService
    {
        private readonly EmailService _emailService;
        private readonly InventoryService _inventoryService;
        private readonly LoyaltyService _loyaltyService;

        // ... Constructor injection ...

        public void PlaceOrder(Order order)
        {
            SaveToDatabase(order);

            // Gọi trực tiếp service khác
            _emailService.SendEmail(order);
            _inventoryService.DeductStock(order);
            _loyaltyService.AddPoints(order);
            // Nhược điểm: Nếu muốn thêm gửi SMS, bạn lại phải sửa class này!
        }

        public void SaveToDatabase(Order order)
        {
            //method...
        }
    }
    */

    public interface IOrderObserver
    {
        void Update(Order order);
    }

    public interface IOrderSubject
    {
        void Attach(IOrderObserver observer);
        void Detach(IOrderObserver observer);
        void Notify(Order order);
    }

    //concreteObserver
    public class EmailNotifier : IOrderObserver
    {
        public void Update(Order order)
        {
            Console.WriteLine($"Email send order {order.orderID}");
        }
    }

    public class InventoryManager : IOrderObserver
    {
        public void Update(Order order)
        {
            Console.WriteLine($"Warehouse received order {order.orderID}");
        }
    }

    public class OrderService : IOrderSubject
    {
        private readonly List<IOrderObserver> _observer = new List<IOrderObserver>();
        public void Attach(IOrderObserver observer)
        {
            _observer.Add(observer);
        }
        public void Detach(IOrderObserver observer)
        {
            _observer.Remove(observer);
        }
        public void Notify(Order order)
        {
            foreach (var observer in _observer)
            {
                observer.Update(order);
            }
        }

        public void PlaceOrder(Order order)
        {
            Console.WriteLine($"Save order {order.orderID} to database");
            //Ko cần quan tâm notify cho ai
            Notify(order);
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            var orderService = new OrderService();
            var emailSys = new EmailNotifier();
            var inventorySys = new InventoryManager();

            orderService.Attach(emailSys);
            orderService.Attach(inventorySys);

            orderService.PlaceOrder(new Order {orderID = 1234});
        }
    }
}