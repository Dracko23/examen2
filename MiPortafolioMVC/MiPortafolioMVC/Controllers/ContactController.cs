using Microsoft.AspNetCore.Mvc;
using MiPortafolioMVC.Data;
using MiPortafolioMVC.Models;

public class ContactController : Controller
{
    private readonly ApplicationDbContext _context;

    public ContactController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Contact
    public IActionResult Index()
    {
        return View(new ContactForm());
    }

    // POST: /Contact/Contacto
    [HttpPost]
    public IActionResult Contacto(ContactForm model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var mensaje = new ContactMessage
        {
            Nombre = model.Nombre,
            Email = model.Email,
            Asunto = model.Asunto,
            Mensaje = model.Mensaje,
            FechaEnvio = DateTime.UtcNow
        };

        _context.ContactMessages.Add(mensaje);
        _context.SaveChanges();

        TempData["ContactoOk"] = "Tu mensaje fue enviado correctamente.";

        return RedirectToAction("Index");
    }
}
