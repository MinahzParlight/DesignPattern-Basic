namespace Adapter
{
    /*
    Giả sử hệ thống đang có sẵn 1 interface Ilogger . Yêu cầu tích hợp thêm ElasticSearchLogger với hàm  có tên SendLogToServer()
    và bắt buộc truyền vào đối tượng JSON. 
    Mã nguồn cũ không được thay đổi
    */

    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string error);
    }

    // Class mới hoàn toàn không tích hợp với ILogger cũ
    public class ElasticSearchLogger
    {
        public void SendLogToServer(string jsonPayload, int severityLevel)
        {
            Console.WriteLine($"[ElasticSearch] (Level {severityLevel}) Đã đẩy lên mây: {jsonPayload}");
        }
    }

    public class ElasticSearchAdapter
    {
        private readonly ElasticSearchLogger _thirdPartyLogger;

        public ElasticSearchAdapter()
        {
            _thirdPartyLogger = new ElasticSearchLogger();
        }

        public void LoginInfo(string message)
        {
            string json = $"{{ 'msg': '{message}', 'time': '{DateTime.Now}' }}";
            
            _thirdPartyLogger.SendLogToServer(json,severityLevel: 1);
        }

        public void LogError(string error)
        {
            string json = $"{{ 'error': '{error}' }}";
            _thirdPartyLogger.SendLogToServer(json, severityLevel: 5);
        }
    }

    // Vẫn gọi ILogger bình thường không phụ thuộc vào hàm mới
    public class OrderService
    {
        private readonly ILogger _logger;

        // Phụ thuộc vào interface chuẩn của hệ thống
        public OrderService(ILogger logger)
        {
            _logger = logger;
        }

        public void ProcessOrder()
        {         
            // Gọi log theo chuẩn hệ thống
            _logger.LogInfo("Bắt đầu xử lý đơn hàng");
            
            try
            {
                throw new Exception("Lỗi kết nối DB");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        }
    }
}