using MiniML.API.Models;
using System.Globalization;

namespace MiniML.API.Services;

public class DateRangeValidationService : IDateRangeValidationService
{
    private readonly ILogger<DateRangeValidationService> _logger;

    public DateRangeValidationService(ILogger<DateRangeValidationService> logger)
    {
        _logger = logger;
    }

    public async Task<DateRangeValidationResponse> ValidateDateRangesAsync(DateRangeValidationRequest request)
    {
        try
        {
            // Parse dates
            if (!DateTime.TryParse(request.TrainingPeriod.StartDate, out var trainingStart) ||
                !DateTime.TryParse(request.TrainingPeriod.EndDate, out var trainingEnd) ||
                !DateTime.TryParse(request.TestingPeriod.StartDate, out var testingStart) ||
                !DateTime.TryParse(request.TestingPeriod.EndDate, out var testingEnd) ||
                !DateTime.TryParse(request.SimulationPeriod.StartDate, out var simulationStart) ||
                !DateTime.TryParse(request.SimulationPeriod.EndDate, out var simulationEnd))
            {
                return new DateRangeValidationResponse
                {
                    IsValid = false,
                    Message = "Invalid date format. Please use YYYY-MM-DD format."
                };
            }

            // Validate date order
            if (trainingStart >= trainingEnd)
            {
                return new DateRangeValidationResponse
                {
                    IsValid = false,
                    Message = "Training period start date must be before end date."
                };
            }

            if (testingStart >= testingEnd)
            {
                return new DateRangeValidationResponse
                {
                    IsValid = false,
                    Message = "Testing period start date must be before end date."
                };
            }

            if (simulationStart >= simulationEnd)
            {
                return new DateRangeValidationResponse
                {
                    IsValid = false,
                    Message = "Simulation period start date must be before end date."
                };
            }

            // Validate sequential order
            if (trainingEnd >= testingStart)
            {
                return new DateRangeValidationResponse
                {
                    IsValid = false,
                    Message = "Training period must end before testing period starts."
                };
            }

            if (testingEnd >= simulationStart)
            {
                return new DateRangeValidationResponse
                {
                    IsValid = false,
                    Message = "Testing period must end before simulation period starts."
                };
            }

            // Calculate summaries
            var summary = new ValidationSummary
            {
                Training = CalculatePeriodSummary(trainingStart, trainingEnd, "Training"),
                Testing = CalculatePeriodSummary(testingStart, testingEnd, "Testing"),
                Simulation = CalculatePeriodSummary(simulationStart, simulationEnd, "Simulation")
            };

            // Generate chart data
            var chartData = GenerateChartData(trainingStart, trainingEnd, testingStart, testingEnd, simulationStart, simulationEnd);

            return new DateRangeValidationResponse
            {
                IsValid = true,
                Message = "Date ranges validated successfully!",
                Summary = summary,
                ChartData = chartData
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating date ranges");
            return new DateRangeValidationResponse
            {
                IsValid = false,
                Message = "An error occurred while validating date ranges."
            };
        }
    }

    private PeriodSummary CalculatePeriodSummary(DateTime startDate, DateTime endDate, string periodName)
    {
        var days = (endDate - startDate).Days + 1; // Include both start and end dates
        
        // Mock record count based on days (in real implementation, this would query the actual dataset)
        var records = days * 1000; // Assuming 1000 records per day on average

        return new PeriodSummary
        {
            Records = records,
            Days = days,
            Range = $"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}"
        };
    }

    private ChartData GenerateChartData(DateTime trainingStart, DateTime trainingEnd, 
                                      DateTime testingStart, DateTime testingEnd,
                                      DateTime simulationStart, DateTime simulationEnd)
    {
        var labels = new List<string>();
        var trainingData = new List<int>();
        var testingData = new List<int>();
        var simulationData = new List<int>();

        // Generate monthly data for 2021
        var currentDate = new DateTime(2021, 1, 1);
        var endDate = new DateTime(2021, 12, 31);

        while (currentDate <= endDate)
        {
            var monthLabel = currentDate.ToString("MMM", CultureInfo.InvariantCulture);
            labels.Add(monthLabel);

            var monthStart = new DateTime(currentDate.Year, currentDate.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            // Calculate records for each period in this month
            var trainingRecords = CalculateOverlapRecords(trainingStart, trainingEnd, monthStart, monthEnd);
            var testingRecords = CalculateOverlapRecords(testingStart, testingEnd, monthStart, monthEnd);
            var simulationRecords = CalculateOverlapRecords(simulationStart, simulationEnd, monthStart, monthEnd);

            trainingData.Add(trainingRecords);
            testingData.Add(testingRecords);
            simulationData.Add(simulationRecords);

            currentDate = currentDate.AddMonths(1);
        }

        return new ChartData
        {
            Labels = labels,
            Datasets = new List<ChartDataset>
            {
                new ChartDataset
                {
                    Label = "Training",
                    Data = trainingData,
                    BackgroundColor = "rgba(76, 175, 80, 0.8)",
                    BorderColor = "rgba(76, 175, 80, 1)",
                    BorderWidth = 1
                },
                new ChartDataset
                {
                    Label = "Testing",
                    Data = testingData,
                    BackgroundColor = "rgba(255, 152, 0, 0.8)",
                    BorderColor = "rgba(255, 152, 0, 1)",
                    BorderWidth = 1
                },
                new ChartDataset
                {
                    Label = "Simulation",
                    Data = simulationData,
                    BackgroundColor = "rgba(33, 150, 243, 0.8)",
                    BorderColor = "rgba(33, 150, 243, 1)",
                    BorderWidth = 1
                }
            }
        };
    }

    private int CalculateOverlapRecords(DateTime periodStart, DateTime periodEnd, DateTime monthStart, DateTime monthEnd)
    {
        var overlapStart = periodStart > monthStart ? periodStart : monthStart;
        var overlapEnd = periodEnd < monthEnd ? periodEnd : monthEnd;

        if (overlapStart > overlapEnd)
            return 0;

        var overlapDays = (overlapEnd - overlapStart).Days + 1;
        return overlapDays * 1000; // Mock: 1000 records per day
    }
}
