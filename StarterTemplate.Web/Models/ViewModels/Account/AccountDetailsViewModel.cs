namespace StarterTemplate.Web.Models.ViewModels.Account;

public class AccountDetailsViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string? PhoneNumber { get; set; } = string.Empty;
}