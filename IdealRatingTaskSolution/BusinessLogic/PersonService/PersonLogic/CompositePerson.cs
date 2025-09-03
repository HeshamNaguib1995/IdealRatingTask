using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.PersonService.DTOs;
using Domain;
using Microsoft.Extensions.Options;

namespace BusinessLogic.PersonService.CompositePersonService
{
    public class CompositePerson :IPersonService
    {
        private List<IPersonService> PersonServices = new List<IPersonService>();
        private readonly DataContext _Context;
        private readonly IOptions<CSVMatrial> _Matrial;
        public CompositePerson(DataContext Context , IOptions<CSVMatrial> Cmat )
        {
            _Context = Context;
            _Matrial = Cmat;
        }
        public async Task<List<PersonResponse>> ReadData(string? personName, string? Country)
        {
            List<PersonResponse> PersonList = new();
            PersonServices.Add(new PersonCSV(_Matrial));
            PersonServices.Add(new PersonData(_Context));
            foreach (var PersonService in PersonServices)
            {
                PersonList.AddRange(await PersonService.ReadData(personName, Country));
            }
            return PersonList;
        }
    }
}
