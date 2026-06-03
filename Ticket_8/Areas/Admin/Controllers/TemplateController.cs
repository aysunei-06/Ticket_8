using Microsoft.AspNetCore.Mvc;
using Ticket_8.Areas.Admin.Models;
using Ticket_8.DAL;
using Ticket_8.Models;
using Ticket_8.Utilities.Enums;
using Ticket_8.Utilities.Extensions;

namespace Ticket_8.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TemplateController : Controller
    {
        public readonly AppDBContext _context;
        public readonly IWebHostEnvironment _env;

        public TemplateController(AppDBContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            List<Template> templates = _context.Templates.ToList();

            return View(templates);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            if (!await vm.Photo.ValidatorType("image/"))
            {
                ModelState.AddModelError(string.Empty, "File Type is wrong");
                return View(vm);
            }
            if (!await vm.Photo.ValidatorSize(2, FileSize.Mb)){
                ModelState.AddModelError(string.Empty, "File Type is wrong");
                return View(vm);
            }

            Template template = new Template
            {
                Title = vm.Title,
                Description = vm.Description,
                ImageUrl = await vm.Photo.CreateFile(_env.WebRootPath, "assets", "images")
            };

            await _context.Templates.AddAsync(template);
            await  _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }



        public  IActionResult Detail(int? id)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            Template template = _context.Templates.FirstOrDefault(x => x.Id == id);

            if (template == null)
            {
                return NotFound();
            }
            return View(template);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            Template template = _context.Templates.FirstOrDefault(x => x.Id == id);

            if (template == null)
            {
                return NotFound();
            }
            template.ImageUrl.DeleteFile(_env.WebRootPath, "assets", "images");

            _context.Templates.Remove(template);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Update(int? id)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            Template template = _context.Templates.FirstOrDefault(x => x.Id == id);

            if (template == null)
            {
                return NotFound();
            }
            UpdateVM vm = new UpdateVM
            {
                Title= template.Title,
                Description= template.Description,
                ImageUrl= template.ImageUrl,
            };

            return View(vm);
        }
        [HttpPost]

        public async Task<IActionResult> Update(int? id, UpdateVM updateVm)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            Template template = _context.Templates.FirstOrDefault(x => x.Id == id);

            if (template == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(updateVm);
            }

            if (updateVm.Photo != null)
            {
                if (!await updateVm.Photo.ValidatorType("image/"))
                {
                    ModelState.AddModelError(string.Empty, "File Type is wrong");
                    return View(updateVm);
                }
                if (!await updateVm.Photo.ValidatorSize(2, FileSize.Mb))
                {
                    ModelState.AddModelError(string.Empty, "File Type is wrong");
                    return View(updateVm);
                }

                template.ImageUrl.DeleteFile(_env.WebRootPath, "assets", "images");
                template.ImageUrl = await updateVm.Photo.CreateFile(_env.WebRootPath, "assets", "images");
            }

            template.Title = updateVm.Title;
            template.Description = updateVm.Description;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

    }
}
