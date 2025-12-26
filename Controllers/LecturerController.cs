using Microsoft.AspNetCore.Mvc;
using wsADO.DAO;
using wsADO.Models;

namespace wsADO.Controllers;

public class LecturerController : Controller
{
    private LecturerDAO db = new LecturerDAO();
    public IActionResult Index(Lecturer lecturer)
    {
        List<Lecturer> lecturers = db.GetAllLecturers();
        return View(lecturers);

    }
    public IActionResult Details(int lecturerId)
    {
        Lecturer lecturer = db.GetLecturerDetails(lecturerId);

        return View(lecturer);
    }}