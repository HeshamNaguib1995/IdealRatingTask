using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.PersonService.DTOs;
using Domain;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.PersonService.CompositePersonService
{
    public class PersonData : IPersonService
    {
        private readonly DataContext _dataContext;
        public PersonData(DataContext context)
        {
            _dataContext = context;
        }
        public async Task<List<PersonResponse>> ReadData(string? PersonName, string? counrty)
        {
            IQueryable<PersonDetail> personDetails = _dataContext.PersonDetails.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(PersonName))
            {
                personDetails = personDetails.Where(x => x.Name.Contains(PersonName));
            }
            if (!string.IsNullOrWhiteSpace(counrty))
            {
                personDetails = personDetails.Where(x => x.Country.Contains(counrty));
            }
            var Res = await personDetails.Select(x => PersonMapping.map(x)).ToListAsync();
            return Res;
        }
    }

}
