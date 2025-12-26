using MySqlConnector; 
using wsADO.Models;

namespace wsADO.DAO
{    public class CourseDAO{
      string connectionString = "server=43.134.133.184;port=3306;uid=test;pwd=Password2025@;database=testdb;SslMode=none";
public List<Course> GetAllCourses() {
List<Course> courses = new List<Course>();
using (MySqlConnection conn = new MySqlConnection(connectionString)) 
{
      conn.Open();
string sql=@"SELECT * FROM Course";
MySqlCommand cmd = new MySqlCommand(sql, conn);
MySqlDataReader reader = cmd.ExecuteReader();
while (reader.Read()) {
Course course = new Course() {
Id= (int)reader["Id"],
Code = (string)reader["Code"],
Name = (string)reader["Name"],
Description = (string)reader["Description"],
};
courses.Add(course);
}
conn.Close();}
return courses;
}
public Course GetCourseDetailById(int courseId)
        {
            Course course = null;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT * FROM Course WHERE Id = @Id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", courseId);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    course = new Course()
                    {
                        Id = (int)reader["Id"],
                        Code = (string)reader["Code"],
                        Name = (string)reader["Name"],
                        Description = (string)reader["Description"],
                    };
                }
                conn.Close();
            }
            return course;
        }
    }}