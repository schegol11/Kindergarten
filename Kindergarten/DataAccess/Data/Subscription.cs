using Kindergarten.DataAccess.Entity;
using HotChocolate;
using HotChocolate.Types;

namespace Kindergarten.DataAccess.Data;

public class Subscription
{
    [Subscribe]
    [Topic("ServiceCreated")]
    public PaidService OnServiceCreated([EventMessage] PaidService service) => service;

    [Subscribe]
    [Topic("PaymentReceived")]
    public Payment OnPaymentReceived([EventMessage] Payment payment) => payment;
}
