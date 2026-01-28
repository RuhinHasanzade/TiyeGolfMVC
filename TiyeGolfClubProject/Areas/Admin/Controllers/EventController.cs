using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Tracing;
using System.Threading.Tasks;
using TiyeGolfClubProject.Context;
using TiyeGolfClubProject.Helpers;
using TiyeGolfClubProject.Models;
using TiyeGolfClubProject.ViewModels.EventViewModels;

namespace TiyeGolfClubProject.Areas.Admin.Controllers;

[Area("Admin")]
public class EventController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _enviroment;
    private readonly string folderPath;

    public EventController(AppDbContext context,IWebHostEnvironment environment)
    {
        _context = context;
        _enviroment = environment;
        folderPath = Path.Combine(_enviroment.WebRootPath, "images");
    }
    public async Task<IActionResult> Index()
    {
        var events = await _context.Events.Select(e => new EventGetVm()
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            ImagePath = e.ImageUrl,
            Price = e.Price,
            City = e.Location.City,
            Country = e.Location.Country,
            EventDate = e.EventDate
        }).ToListAsync();
        return View(events);
    }

    public async Task<IActionResult> Create()
    {
        await SendLocationWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(EventCreateVm vm)
    {
        await SendLocationWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        var isExistLocation = await _context.Locations.AnyAsync(l=>l.Id == vm.LocationId);
        if(!isExistLocation)
        {
            ModelState.AddModelError("LocationId", "Not Fount");
        }

        if(vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "You can upload file maximum 2 MB");
            return View(vm);
        }
        
        if(!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "Upload file with image type");
            return View(vm);
        }

        string uniqueImagePath = await vm.Image.FileUpload(folderPath);

        var newEvent = new Event()
        {
            Title = vm.Title,
            Description = vm.Description,
            EventDate = vm.EventDate,
            Price = vm.Price,
            ImageUrl = uniqueImagePath,
            LocationId = vm.LocationId
        };

        await _context.Events.AddAsync(newEvent);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Update(int id)
    {
        var upEvent = await _context.Events.FindAsync(id);
        if(upEvent is null)
        {
            return NotFound();
        }
        await SendLocationWithViewBag();
        EventUpdateVm eventUpdateVm = new()
        {
            Id = upEvent.Id,
            Title = upEvent.Title,
            Description = upEvent.Description,
            EventDate = upEvent.EventDate,
            Price = upEvent.Price,
            LocationId = upEvent.LocationId
        };
        return View(eventUpdateVm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(EventUpdateVm vm)
    {
        await SendLocationWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        var checkEvent = await _context.Events.FindAsync(vm.Id);

        if(checkEvent is null)
        {
            return NotFound();
        }

        var isExistLocation = await _context.Locations.AnyAsync(l => l.Id == vm.LocationId);
        if (!isExistLocation)
        {
            ModelState.AddModelError("LocationId", "Not Fount");
        }

        if (vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "You can upload file maximum 2 MB");
            return View(vm);
        }

        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "Upload file with image type");
            return View(vm);
        }


        checkEvent.Title = vm.Title;
        checkEvent.Description = vm.Description;
        checkEvent.Price = vm.Price;
        checkEvent.EventDate = vm.EventDate;
        if(vm.Image is not null)
        {
            string uniqueImgPath = await vm.Image.FileUpload(folderPath);
            string deletedImgPath = Path.Combine(folderPath, checkEvent.ImageUrl);
            FileHelper.DeleteFile(deletedImgPath);
            checkEvent.ImageUrl = uniqueImgPath;
        }

        _context.Events.Update(checkEvent);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");

    }

    public async Task<IActionResult> Delete(int id)
    {
       var delEvent = await  _context.Events.FindAsync(id);
        if (delEvent is null)
            return BadRequest();

       _context.Events.Remove(delEvent);
        await _context.SaveChangesAsync();
        string path = Path.Combine(folderPath, delEvent.ImageUrl);

        FileHelper.DeleteFile(path);

        return RedirectToAction("Index");
    }



    private async Task SendLocationWithViewBag()
    {
        var locations = await _context.Locations.ToListAsync();

        ViewBag.Locations = locations;

    }
}
