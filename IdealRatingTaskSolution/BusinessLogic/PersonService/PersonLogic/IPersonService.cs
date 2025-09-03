using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.PersonService.DTOs;
using Domain.Entities;

namespace BusinessLogic.PersonService.CompositePersonService
{
    public interface IPersonService
    {
        Task<List<PersonResponse>> ReadData(string? PersonName, string? counrty);
    }
}
