using System.ComponentModel.DataAnnotations;

namespace CarDealer.Core.Models;

/// <summary>
/// Someone in the sales team whose number can be put on individual adverts. A car with a salesperson
/// shows their name, phone and WhatsApp; a car without one shows the seller's or the dealership's.
/// </summary>
public class Salesperson
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the name."), StringLength(80)]
    public string Name { get; set; } = "";

    [StringLength(30), Phone]
    public string? Phone { get; set; }

    /// <summary>Saved as "+44 7700900123" (see <see cref="WhatsAppNumber"/>).</summary>
    [StringLength(30)]
    public string? WhatsApp { get; set; }

    /// <summary>Whose team: null = the site owner's; otherwise a marketplace dealer's.</summary>
    public int? SellerId { get; set; }
    public Seller? Seller { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Car> Cars { get; set; } = [];

    public string PhoneLink => new((Phone ?? "").Where(c => char.IsDigit(c) || c == '+').ToArray());

    public string? WhatsAppLink(string? message = null) =>
        new DealerOptions { WhatsApp = WhatsApp }.WhatsAppLink(message);

    public bool HasContact => !string.IsNullOrWhiteSpace(Phone) || !string.IsNullOrWhiteSpace(WhatsApp);
}
