using Recruit.Vacancies.Client.Domain.Entities;
using System.Collections.Generic;
using System.IO;

namespace Recruit.Vacancies.Client.Application.Services.Reports;

public interface IReportService
{
    void WriteReportAsCsv(Stream stream, List<QaCsvReport> report);
}