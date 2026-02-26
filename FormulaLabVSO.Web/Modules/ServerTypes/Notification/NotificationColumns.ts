import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { NotificationStatus } from "../Modules/Notification.Notification.NotificationStatus";
import { NotificationRow } from "./NotificationRow";

export interface NotificationColumns {
    Id: Column<NotificationRow>;
    NotificationId: Column<NotificationRow>;
    EventType: Column<NotificationRow>;
    RequestCustomerName: Column<NotificationRow>;
    ToUserUsername: Column<NotificationRow>;
    Channel: Column<NotificationRow>;
    Message: Column<NotificationRow>;
    Status: Column<NotificationRow>;
    SentOn: Column<NotificationRow>;
    CreatedOn: Column<NotificationRow>;
}

export class NotificationColumns extends ColumnsBase<NotificationRow> {
    static readonly columnsKey = 'Notification.Notification';
    static readonly Fields = fieldsProxy<NotificationColumns>();
}

[NotificationStatus]; // referenced types