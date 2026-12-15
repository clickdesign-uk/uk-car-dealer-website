using CarDealer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarDealer.Web.Controllers;

/// <summary>
/// The sales team: people whose phone / WhatsApp can be shown on individual adverts.
/// The site owner manages their own team; on a marketplace each dealer manages theirs.
/// </summary>
[Authorize(Roles = AppRoles.AdminOrStaff)]
[Route("admin/sales-team")]
public class AdminSalesTeamController(AppDbContext db, CurrentUser me) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var people = await me.Salespeople(db).AsNoTracking()
            .OrderByDescending(p => p.IsActive).ThenBy(p => p.Name)
            .Select(p => new SalespersonRow(p, p.Cars.Count(c => c.Status == CarStatus.Available || c.Status == CarStatus.Reserved)))
            .ToListAsync();
        return View(people);
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save(int id, string? name, string? phone, string? whatsAppCode, string? whatsAppNumber, bool isActive)
    {
        name = name?.Trim();
        phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        var (whatsApp, whatsAppError) = WhatsAppNumber.Read(whatsAppCode, whatsAppNumber);

        string? error = null;
        if (string.IsNullOrEmpty(name))
            error = "Please enter the salesperson's name.";
        else if (phone is null && whatsApp is null && whatsAppError is null)
            error = "Please enter a phone or WhatsApp number - that's what shows on the adverts.";
        else if (phone is not null && (phone.Length > 30 || phone.Count(char.IsAsciiDigit) < 10 || phone.Any(c => !char.IsAsciiDigit(c) && !" +-()".Contains(c))))
            error = "Enter a valid phone number, e.g. 07700 900123.";
        else
            error = whatsAppError;
        if (error is not null)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Index));
        }

        Salesperson? person;
        if (id == 0)
        {
            person = new Salesperson { SellerId = me.SellerId };
            db.Salespeople.Add(person);
        }
        else
        {
            person = await me.Salespeople(db).FirstOrDefaultAsync(p => p.Id == id);
            if (person is null)
                return NotFound();
        }
        person.Name = name![..Math.Min(name!.Length, 80)];
        person.Phone = phone;
        person.WhatsApp = whatsApp;
        person.IsActive = isActive;
        await db.SaveChangesAsync();

        TempData["Message"] = id == 0 ? $"{person.Name} added. Choose them on a car's form to show their number." : $"{person.Name} saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var person = await me.Salespeople(db).FirstOrDefaultAsync(p => p.Id == id);
        if (person is null)
            return NotFound();
        db.Salespeople.Remove(person); // their cars go back to the main number (FK set null)
        await db.SaveChangesAsync();
        TempData["Message"] = $"{person.Name} removed. Their cars now show the main number.";
        return RedirectToAction(nameof(Index));
    }

    public record SalespersonRow(Salesperson Person, int LiveCars);
}
