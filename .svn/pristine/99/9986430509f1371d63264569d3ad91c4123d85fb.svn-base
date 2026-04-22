using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTPS5.BsnsOps.Model.Events
{
    public class AttendantRefill
    {
        public long id { get; set; } // internal Identifier.
        public string? userName { get; set; } // Name of the user.
        public string? roomNumber { get; set; } // room number this refill is associated with.
        public string? barId { get; set; } // barId this refill is associated with
        public string? productPhoneId { get; set; } // Phone code of the product.  It is used because it is possible that
                                                    // in the future multiple products will have the same name but different 
                                                    // sizes. 
        public string? productName { get; set; } // Name of the product that needs to be refilled.
        public long quantity { get; set; } // quantity of the product to refill.
    }
}
