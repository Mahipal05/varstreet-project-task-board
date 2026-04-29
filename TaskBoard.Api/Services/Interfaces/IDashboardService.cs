using TaskBoard.Api.DTOs;

namespace TaskBoard.Api.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
}
