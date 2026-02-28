import { registerEnum } from "@serenity-is/corelib";

export enum RequestStatus {
    Draft = 10,
    Submitted = 20,
    InProgress = 30,
    AwaitingFormula = 40,
    FormulaSubmitted = 50,
    PendingIngredients = 60,
    ReadyForLab = 70,
    LabWorkInProgress = 80,
    InternalQC = 90,
    SurveySent = 100,
    FeedbackReceived = 110,
    ReworkRequired = 120,
    Completed = 130,
    Cancelled = 140,
    Rejected = 150
}
registerEnum(RequestStatus, 'FormulaLabVSO.Modules.Request.Request.RequestStatus', 'Request.RequestStatus');