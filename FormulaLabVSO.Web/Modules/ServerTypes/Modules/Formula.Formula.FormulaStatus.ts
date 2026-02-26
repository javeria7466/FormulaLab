import { registerEnum } from "@serenity-is/corelib";

export enum FormulaStatus {
    Draft = 1,
    SubmittedToLab = 5,
    Approved = 10,
    Locked = 20
}
registerEnum(FormulaStatus, 'FormulaLabVSO.Modules.Formula.Formula.FormulaStatus', 'FormulaLabVSO.FormulaStatus');