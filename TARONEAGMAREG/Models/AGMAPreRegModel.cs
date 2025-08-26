using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TARONEAGMAREG.Models
{
    public class AGMAPreRegModel
    {
        public int Id { get; set; }
        public string AccountNo { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int VenueId { get; set; }
        public string Venue { get; set; }
        public int MemberTypeId { get; set; }
        public string MemberType { get; set; }
        public string MobileNo { get; set; }
    }
}