namespace PrototypeNew
{
    /*
    Đối với C# 9, ta có thể dùng record để chứa các dữ liệu bất biến. Sử dụng with để tạo prototype 
    */
    public record Invoice(string CustomerName, decimal TotalAmount, string Status);

    class Program
    {
        static void Main()
        {
            // Khởi tạo bản gốc
            var originalInvoice = new Invoice("Nguyễn Văn A", 1000000, "Draft");

            // Giữ nguyên mọi thứ, chỉ thay đổi mỗi trạng thái thành "Paid"
            var paidInvoice = originalInvoice with { Status = "Paid" };
            
            var anotherCustomer = originalInvoice with { CustomerName = "Trần Thị B" };

            Console.WriteLine(originalInvoice); 
            
            Console.WriteLine(paidInvoice);    
        }
    }
}