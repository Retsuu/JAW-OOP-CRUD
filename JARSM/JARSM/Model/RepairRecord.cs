using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JARSM.Datacon;
using JARSM.Interface;
using JARSM.Model;

namespace JARSM.Model
{
    public class RepairRecord
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string VehicleType { get; set; }
        public string Issues { get; set; }
        public DateTime RepairSchedule { get; set; }
        public string Address { get; set; }
        public string PaymentMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public string Mechanic { get; set; }
    }

}

