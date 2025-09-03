using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain;
using BusinessLogic.PersonService.DTOs;
using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;
using BusinessLogic.Global_Methods;
using BenchmarkDotNet.Toolchains.Roslyn;
using Microsoft.Extensions.Options;
namespace BusinessLogic.PersonService.CompositePersonService
{
    public class PersonCSV : IPersonService
    {
        private readonly CSVMatrial _Matrial;
        public PersonCSV(IOptions<CSVMatrial> CM ) 
        {
            _Matrial = CM.Value;
        }
        public async Task<List<PersonResponse>> ReadData(string? PersonName, string? counrty)
        {
            string ?FilePath = _Matrial.FilePath;
            var People = CSVReader.GetCSVData<PersonEntityCSV>(FilePath, new PersonMap());
            if (!string.IsNullOrWhiteSpace(PersonName))
            {
                People = People.Where(x => $"{x.FirstName??""} {x.LastName??""}"
                                              .ToLower()
                                              .Trim()
                                              .Contains($"{PersonName.Trim().ToLower()}")
                                       ).ToList();
            }
            if (!string.IsNullOrWhiteSpace(counrty))
            {
                People = People.Where(x => (x.FullAddress.Split(",").Length == 2 ?
                                            x.FullAddress.Split(",")[1] : x.FullAddress.Split(",")[0]??"")
                                              .ToLower()
                                              .Trim()
                                              .Contains($"{counrty.Trim().ToLower()}")
                                       ).ToList();
            }
            var Res = People.Select(x =>PersonMapping.map(x));
            return Res.ToList();
        }
    }
}
