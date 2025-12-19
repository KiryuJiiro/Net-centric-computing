using System.Collections.Generic;

namespace CustomerRegistrationform.Models
{
    public class CustomerViewModel
    {
        public Customer customer { get; set; }
        public List<string> PaymentMethod { get; set; }
    }
}
