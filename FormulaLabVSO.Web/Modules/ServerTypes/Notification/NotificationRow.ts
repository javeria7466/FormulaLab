import { fieldsProxy } from "@serenity-is/corelib";

export interface NotificationRow {
    Id?: number;
    NotificationId?: string;
    EventType?: string;
    RequestId?: number;
    ToUserId?: number;
    Channel?: string;
    Message?: string;
    Status?: string;
    SentOn?: string;
    CreatedOn?: string;
    RequestCustomerName?: string;
    ToUserUsername?: string;
}

export abstract class NotificationRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'EventType';
    static readonly localTextPrefix = 'Notification.Notification';
    static readonly deletePermission = 'Notification:General';
    static readonly insertPermission = 'Notification:General';
    static readonly readPermission = 'Notification:General';
    static readonly updatePermission = 'Notification:General';

    static readonly Fields = fieldsProxy<NotificationRow>();
}