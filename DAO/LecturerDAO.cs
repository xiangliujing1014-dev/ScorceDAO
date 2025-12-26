using MySqlConnector; 
using wsADO.Models;

namespace wsADO.DAO
{
    public class LecturerDAO{

string connectionString = "server=43.134.133.184;port=3306;uid=test;pwd=Password2025@;database=testdb;SslMode=none";
public List<Lecturer> GetAllLecturers() {
    List<Lecturer> lecturers = new List<Lecturer>();
    using (MySqlConnection conn = new MySqlConnection(connectionString)) {
conn.Open();
string sql=@"SELECT * FROM Lecturer";
MySqlCommand cmd = new MySqlCommand(sql, conn);
MySqlDataReader reader = cmd.ExecuteReader();
while (reader.Read()) {
    Lecturer lecturer = new Lecturer() {
        Id = (int)reader["Id"],
        Username = (string)reader["Username"],
        FirstName = (string)reader["FirstName"],
        LastName = (string)reader["LastName"],
    };
    lecturers.Add(lecturer);
}
conn.Close();}
return lecturers;
}
public Lecturer GetLecturerDetails(int lecturerId)
{
    Lecturer lecturer = null;
    using (MySqlConnection conn = new MySqlConnection(connectionString))
    {
        conn.Open();
        // 1. 先查询讲师基本信息
        string sqlLecturer = "SELECT * FROM Lecturer WHERE Id = @Id";
        MySqlCommand cmd1 = new MySqlCommand(sqlLecturer, conn);
        cmd1.Parameters.AddWithValue("@Id", lecturerId);
        
        using (MySqlDataReader reader = cmd1.ExecuteReader())
        {
            if (reader.Read())
            {
                lecturer = new Lecturer {
                    Id = (int)reader["Id"],
                    Username = (string)reader["Username"],
                    FirstName = (string)reader["FirstName"],
                    LastName = (string)reader["LastName"],
                    Courses = new List<Course>() // 初始化课程列表
                };
            }
        }

        // 2. 如果讲师存在，查询他教的所有课程 (使用 JOIN)
        if (lecturer != null)
        {
            string sqlCourses = @"SELECT c.Id, c.Code, c.Name 
                                FROM Course c 
                                JOIN LecturerCourse lc ON c.Id = lc.CourseId 
                                WHERE lc.LecturerId = @LecturerId";
            MySqlCommand cmd2 = new MySqlCommand(sqlCourses, conn);
            cmd2.Parameters.AddWithValue("@LecturerId", lecturerId);
            
            using (MySqlDataReader reader = cmd2.ExecuteReader())
            {
                while (reader.Read())
                {
                    lecturer.Courses.Add(new Course {
                        Id = (int)reader["Id"],
                        Code = (string)reader["Code"],
                        Name = (string)reader["Name"]
                    });}}}}
    return lecturer;
    }}}
