using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JARSM.Datacon;
using JARSM.Interface;
using JARSM.Model;


namespace JARSM.Interface
{
    
       
        public interface IRepairRepository
        {
        bool AddRecord(RepairRecord record);
        bool UpdateRecord(RepairRecord record);
        bool DeleteRecord(int id);
        List<RepairRecord> GetAll();
        List<RepairRecord> Search(string keyword);
    }
    
    
}
