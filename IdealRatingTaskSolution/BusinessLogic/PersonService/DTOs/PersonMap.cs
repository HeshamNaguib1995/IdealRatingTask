using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.PersonService.DTOs
{
    public sealed class PersonMap : CsvHelper.Configuration.ClassMap<PersonEntityCSV>
    {
        public PersonMap()
        {
            Map(m => m.FirstName).Name("First Name");
            Map(m => m.LastName).Name("Last Name");
            Map(m => m.PhoneNumber).Name("Number");
            Map(m => m.Countrycode).Name("Country code");
            Map(m => m.FullAddress).Name("Full Address");
        }
    }
}
