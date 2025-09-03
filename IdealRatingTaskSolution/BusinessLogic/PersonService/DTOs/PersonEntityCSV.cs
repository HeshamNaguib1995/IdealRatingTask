using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using CsvHelper;

namespace BusinessLogic.PersonService.DTOs
{
    public class PersonEntityCSV
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Countrycode { get; set; }
        public string PhoneNumber { get; set; }
        public string FullAddress { get; set; }

    }

}
