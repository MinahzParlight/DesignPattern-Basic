namespace AbstractFactory
{
    public interface IDbConnection
    {
        void Open();
    }
    public interface IDbCommand
    {
        void Execute(IDbConnection connection);
    }

    public class SqlConnection : IDbConnection 
    {
        public void Open() => Console.WriteLine("Mở kết nối tới SQL Server...");
    }
    public class SqlCommand : IDbCommand 
    {
        public void Execute(IDbConnection connection) 
        {
            if (!(connection is SqlConnection)) throw new Exception("Lỗi: SqlCommand chỉ chạy được với SqlConnection");
            Console.WriteLine("Thực thi câu lệnh trên SQL Server thành công.");
        }
    }

    public class OracleConnection : IDbConnection
    {
        public void Open() => Console.WriteLine("Mở kết nối tới Oracle DB...");
    }
    public class OracleCommand : IDbCommand 
    {
        public void Execute(IDbConnection connection) 
        {
            if (!(connection is OracleConnection)) throw new Exception("Lỗi: OracleCommand chỉ chạy được với OracleConnection!");
            Console.WriteLine("Thực thi câu lệnh trên Oracle thành công.");
        }
    }

    public interface IDatabaseFactory
    {
        IDbConnection CreateConnection();
        IDbCommand CreateCommand();
    }

    public class SqlServerFactory : IDatabaseFactory
    {
        public IDbConnection CreateConnection() => new SqlConnection();
        public IDbCommand CreateCommand() => new SqlCommand();
    }

    public class OracleFactory : IDatabaseFactory
    {
        public IDbConnection CreateConnection() => new OracleConnection();
        public IDbCommand CreateCommand() => new OracleCommand();
    }

    public class UserRepository
    {
        private readonly IDbConnection _connection;
        private readonly IDbCommand _command;

        // Chỉ cần Inject đúng Factory tương ứng với Database khách hàng đang dùng
        public UserRepository(IDatabaseFactory dbFactory)
        {
            // Nhờ Factory sinh ra một cặp dối tượng tương thích hoàn toàn với nhau
            _connection = dbFactory.CreateConnection();
            _command = dbFactory.CreateCommand();
        }

        public void GetUsers()
        {
            _connection.Open();
            _command.Execute(_connection); 
        }
    }


}