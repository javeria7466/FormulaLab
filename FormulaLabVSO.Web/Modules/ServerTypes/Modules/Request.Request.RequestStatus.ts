import { registerEnum } from "@serenity-is/corelib";

export enum RequestStatus {
    Draft = 1,
    Submitted = 5,
    InProgress = 10,
    Completed = 15,
    Cancelled = 20
}
registerEnum(RequestStatus, 'FormulaLabVSO.Modules.Request.Request.RequestStatus', 'Request.RequestStatus');