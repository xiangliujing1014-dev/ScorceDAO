
using Microsoft.AspNetCore.Mvc;
using wsADO.DAO;
using wsADO.Models;

namespace wsADO.Controllers;

public class CourseController : Controller
{
    private CourseDAO db = new CourseDAO();//repository injection
    public IActionResult Index(Course course)
    {
        List<Course> courses = db.GetAllCourses();
        return View(courses);

    }
    public IActionResult CourseDetails(int courseId)
{
    Course course = db.GetCourseDetailById(courseId);

    if (course == null)
    {
        return NotFound($"Course {courseId} not found");
    }

    return View("CourseDetails", course);
}
}