namespace Bimo.Tools.Attributes.Reports;

public enum ReportSeverity
{
    Information,
    Warning,
    Error,
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class ReportMetricAttribute : Attribute
{
    /// <summary>Name of a report list/table property containing this metric's detail rows.</summary>
    public string? DetailProperty { get; set; }
    public string? Unit { get; set; }
    public string? Format { get; set; }
    public ReportSeverity Severity { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class ReportTextAttribute : Attribute
{
    public ReportSeverity Severity { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class ReportListAttribute : Attribute
{
    public ReportSeverity Severity { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class ReportTableAttribute : Attribute
{
    public ReportSeverity Severity { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class ReportColumnAttribute : Attribute
{
    public string? Unit { get; set; }
    public string? Format { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class ReportElementsAttribute : Attribute { }
