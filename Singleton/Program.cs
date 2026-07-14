namespace Singleton
{
    public class DatabaseConnection
    {   
        //Biến static lưu trữ instance duy nhất
        private static DatabaseConnection _instance;

        //Constructor bắt buộc phải là private để bên ngoài không thể gọi lệnh new
        private DatabaseConnection() 
        { 
            Console.WriteLine("Khởi tạo kết nối Database...");
        }

        //Method hoặc Property static để cung cấp instance ra bên ngoài
        public static DatabaseConnection Instance
        {
            get
            {
                // Nếu chưa có thì tạo mới, nếu có rồi thì trả về instance cũ
                if (_instance == null)
                {
                    _instance = new DatabaseConnection();
                }
                return _instance;
            }
        }
    }
}