namespace UnitConverter.Application.Exceptions;

/// <summary>
/// Exception thrown when a requested unit is not found.
/// </summary>
public class UnitNotFoundException : Exception
{
    public UnitNotFoundException(string unitCode)
        : base($"Unit code '{unitCode}' is not recognized.")
    {
        UnitCode = unitCode;
    }

    public string UnitCode { get; }
}
