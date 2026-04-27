using GreenCarWash.DTOs.Report;

namespace GreenCarWash.Services.Interfaces
{
    public interface IReportService
    {
        Task<ReportDTO> GenerateReport();
    }
}
