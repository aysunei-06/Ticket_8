using Microsoft.AspNetCore.Mvc;
using Ticket_8.DAL;
using Ticket_8.Models;
using Ticket_8.ViewModels;

namespace Ticket_8.Controllers
{
    public class HomeController : Controller
    {
        public readonly AppDBContext _context;

        public HomeController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Template> templates = new List<Template>
            {
                new Template
                {
                    ImageUrl="portfolio-01.jpg",Title="Website-1",Description="Marketing"
                },
                new Template
                {
                    ImageUrl="portfolio-02.jpg",Title="Website-1",Description="Marketing"
                },
                new Template
                {
                    ImageUrl="portfolio-03.jpg",Title="Website-2",Description="Marketing"
                },
                new Template
                {
                    ImageUrl="portfolio-04.jpg",Title="Website-3",Description="Marketing"
                },
                new Template
                {
                    ImageUrl="portfolio-04.jpg",Title="Website-4",Description="Marketing"
                }
            };

            //_context.Templates.AddRange(templates);
            //_context.SaveChanges();

            HomeVM vm = new HomeVM
            {
                Templates = templates,
            };

            return View(vm);
        }
    }
}
