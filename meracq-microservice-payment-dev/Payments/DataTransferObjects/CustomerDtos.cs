namespace Payments.Models
{
  public class CustomerDto
  {
    public required string Email { get; set; }
    public required string StripeCustomerId { get; set; }
  }
}
