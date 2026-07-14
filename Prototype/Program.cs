using System.Text.Json;

namespace Prototype
{
    /*
    Đối với C#, chúng ta có 2 khái niệm là Shallow copy và deep copy
        Shallow copy được hỗ trợ sẵn bằng hàm MemberwiseClone(), tuy nhiên chỉ copy các kiểu dữ liệu giá trị
    như int, bool. Đối với các kiểu tham chiếu, nó chỉ copy vùng nhớ
    nghĩa là sửa bản copy thì bản gốc có thể thay đổi theo
        Deep copy sao chép toàn bộ và tách biệt hoàn toàn với bản gốc, tuy nhiên không có hàm hỗ trợ
    Thường dùng Serialize/Deserialize qua JSON
    */
    public class Author 
    { 
        public string Name { get; set; } 
    }

    public class ReportData
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public Author ReportAuthor { get; set; } // Thuộc tính dạng Reference Type

        public ReportData() { }

        public void LoadDataFromDatabase()
        {
            Title = "Báo cáo doanh thu";
            Content = "Data...";
            ReportAuthor = new Author { Name = "Admin" };
        }

        //Shallow Copy (Chỉ copy vỏ ngoài)
        public ReportData ShallowClone()
        {
            // Hàm có sẵn của object trong C#
            return (ReportData)this.MemberwiseClone(); 
        }

        // Deep Copy (Copy toàn bộ)
        public ReportData DeepClone()
        {
            //Biến thành chuỗi JSON rồi dịch ngược lại
            string json = JsonSerializer.Serialize(this);
            return JsonSerializer.Deserialize<ReportData>(json);
        }
    }




    class Program
    {
        static void Main()
        {
            // Tạo bản gốc
            ReportData original = new ReportData();
            original.LoadDataFromDatabase();

            //Nhân bản Shallow Copy
            ReportData shallowCopy = original.ShallowClone();
            shallowCopy.Title = "Bản sao 1"; 
            shallowCopy.ReportAuthor.Name = "Shallow name"; 

            // AuthorName gốc cũng sẽ bị sửa thành Shallow name
            Console.WriteLine(original.ReportAuthor.Name); 

            // Nhân bản Deep Copy
            ReportData deepCopy = original.DeepClone();
            deepCopy.ReportAuthor.Name = "Deep Name";
            
            // Bản gốc ko bị ảnh hưởng
            Console.WriteLine(original.ReportAuthor.Name);
        }
    }
}