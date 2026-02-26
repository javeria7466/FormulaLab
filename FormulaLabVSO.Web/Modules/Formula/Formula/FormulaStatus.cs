namespace FormulaLabVSO.Modules.Formula.Formula;


[EnumKey("FormulaLabVSO.FormulaStatus")]
public enum FormulaStatus
{
    [Description("Draft")]
    Draft = 1,

    [Description("Submitted To Lab")]
    SubmittedToLab = 5,

    [Description("Approved")]
    Approved = 10,

    [Description("Locked")]
    Locked = 20
}
