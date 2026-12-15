using Xunit;

namespace CarDealer.Tests;

public class SalespersonTests
{
    [Fact]
    public void Phone_link_keeps_only_digits_and_plus() =>
        Assert.Equal("07405810585", new Salesperson { Name = "Ahmed", Phone = "07405 810585" }.PhoneLink);

    [Fact]
    public void WhatsApp_link_uses_the_international_number() =>
        Assert.StartsWith("https://wa.me/447405810585", new Salesperson { Name = "Ahmed", WhatsApp = "+44 7405810585" }.WhatsAppLink("Hi"));

    [Fact]
    public void No_WhatsApp_number_means_no_link() =>
        Assert.Null(new Salesperson { Name = "Ahmed", Phone = "07405 810585" }.WhatsAppLink());

    [Theory]
    [InlineData("07405 810585", null, true)]
    [InlineData(null, "+44 7405810585", true)]
    [InlineData(null, null, false)]
    [InlineData(" ", "", false)]
    public void Has_contact_needs_a_phone_or_WhatsApp(string? phone, string? whatsApp, bool expected) =>
        Assert.Equal(expected, new Salesperson { Name = "Ahmed", Phone = phone, WhatsApp = whatsApp }.HasContact);
}
