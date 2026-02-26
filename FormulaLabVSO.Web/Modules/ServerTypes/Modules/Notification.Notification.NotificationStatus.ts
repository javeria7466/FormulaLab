import { registerEnum } from "@serenity-is/corelib";

export enum NotificationStatus {
    Queued = 1,
    Sent = 2,
    Failed = 3
}
registerEnum(NotificationStatus, 'FormulaLabVSO.Modules.Notification.Notification.NotificationStatus');