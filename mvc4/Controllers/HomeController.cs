using Microsoft.AspNetCore.Mvc;
using mvc4.Data;
using mvc4.Models;
using System.Net;
using System.Net.Mail;

namespace mvc4.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    public HomeController(AppDbContext context) => _context = context;

    public IActionResult Index() => View();
    public IActionResult Skills() => View();
    public IActionResult Projects() => View();
    public IActionResult About() => View();
    public IActionResult Contact() => View();


}