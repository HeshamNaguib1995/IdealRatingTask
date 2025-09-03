using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper.Configuration;
using CsvHelper;
using BenchmarkDotNet.Disassemblers;
using static Microsoft.Diagnostics.Tracing.Analysis.GC.TraceGC;
using Domain.Entities;

namespace BusinessLogic.Global_Methods
{
    public static class CSVReader
    {
        public static List<T> GetCSVData<T>(string filePath, ClassMap ClassMapObj)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,       // CSV contains headers
                PrepareHeaderForMatch = args => args.Header.Trim(), // clean spaces
                IgnoreBlankLines = true
            };
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);
            csv.Context.RegisterClassMap(ClassMapObj);
            var records = csv.GetRecords<T>().ToList();
            return records;
        }
    }
}
