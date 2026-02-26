namespace FormulaLabVSO.Modules.Request.Request;

[EnumKey("Request.RequestStatus")]
public enum RequestStatus
{
    [Description("Draft")]
    Draft = 1,

    [Description("Submitted")]
    Submitted = 5,

    [Description("InProgress")]
    InProgress = 10,

    [Description("Completed")]
    Completed = 15,

    [Description("Cancelled")]
    Cancelled = 20
}