using MiniML.API.Models;

namespace MiniML.API.Services;

public interface IDateRangeValidationService
{
    Task<DateRangeValidationResponse> ValidateDateRangesAsync(DateRangeValidationRequest request);
}
