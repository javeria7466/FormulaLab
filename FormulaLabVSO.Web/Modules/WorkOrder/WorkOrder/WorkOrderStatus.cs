namespace FormulaLabVSO.Modules.WorkOrder.WorkOrder;

[EnumKey("WorkOrder.WorkOrderStatus")]
    public enum WorkOrderStatus
    {
        [Description("Draft")]
        Draft = 10,

        [Description("Assigned")]
        Assigned = 20,

        [Description("In Progress")]
        InProgress = 30,

        [Description("Completed")]
        Completed = 40,

        [Description("Cancelled")]
        Cancelled = 50
    }