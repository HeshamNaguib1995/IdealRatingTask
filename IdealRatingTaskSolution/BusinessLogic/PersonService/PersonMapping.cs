using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.PersonService.DTOs;
using Domain.Entities;

namespace BusinessLogic.PersonService
{
    public static class PersonMapping
    {
        public static PersonResponse map(PersonEntityCSV PE)
        {
            PersonResponse PR = new PersonResponse();
            PR.FirstName = PE.FirstName;
            PR.LastName = PE.LastName;
            PR.TelephoneCode = PE.Countrycode;
            PR.TelephoneNumber = PE.PhoneNumber;
            var FullAddressList = PE.FullAddress.Split(',');
            PR.address = FullAddressList.Length == 2 ? FullAddressList[0] : "";
            PR.country = FullAddressList.Length == 2 ? FullAddressList[1] : FullAddressList[0]; 
            return PR;
        }
        public static PersonResponse map(PersonDetail personDetail)
        {
            PersonResponse PR = new PersonResponse();
            var nameList = personDetail?.Name?.Trim().Split(" ", StringSplitOptions.RemoveEmptyEntries);
            PR.FirstName = nameList?[0]??"";
            PR.LastName = nameList?[1]??"";
            var TelephoneList = personDetail?.TelephoneNumber?.Split("-");
            PR.TelephoneCode = TelephoneList?[0];
            PR.TelephoneNumber = TelephoneList?[1];
            PR.address = personDetail?.Address;
            PR.country = personDetail?.Country;
            return PR;
        }
    }
}
