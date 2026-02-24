namespace Payments.Models
{
  public class CustomerData
  {
    public required string Email { get; set; }
    public required string StripeCustomerId { get; set; }
  }
}