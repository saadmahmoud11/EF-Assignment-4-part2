using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Assignment_4_part2.DbContexts.Inheritance;

[Table("Payments")]
public abstract class Payment
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
}

[Table("CreditCardPayments")]
public class CreditCardPayment : Payment
{
    public string CardNumber { get; set; }
    public string ExpiryDate { get; set; }
}

[Table("CashPayments")]
public class CashPayment : Payment
{
    public string ReceivedBy { get; set; }
}