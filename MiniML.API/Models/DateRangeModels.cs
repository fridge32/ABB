namespace MiniML.API.Models;

public class DateRange
{
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
}

public class DateRangeValidationRequest
{
    public DateRange TrainingPeriod { get; set; } = new();
    public DateRange TestingPeriod { get; set; } = new();
    public DateRange SimulationPeriod { get; set; } = new();
}

public class PeriodSummary
{
    public int Records { get; set; }
    public int Days { get; set; }
    public string Range { get; set; } = string.Empty;
}

public class DateRangeValidationResponse
{
    public bool IsValid { get; set; }
    public string Message { get; set; } = string.Empty;
    public ValidationSummary? Summary { get; set; }
    public ChartData? ChartData { get; set; }
}

public class ValidationSummary
{
    public PeriodSummary Training { get; set; } = new();
    public PeriodSummary Testing { get; set; } = new();
    public PeriodSummary Simulation { get; set; } = new();
}

public class ChartData
{
    public List<string> Labels { get; set; } = new();
    public List<ChartDataset> Datasets { get; set; } = new();
}

public class ChartDataset
{
    public string Label { get; set; } = string.Empty;
    public List<int> Data { get; set; } = new();
    public string BackgroundColor { get; set; } = string.Empty;
    public string BorderColor { get; set; } = string.Empty;
    public int BorderWidth { get; set; } = 1;
}
