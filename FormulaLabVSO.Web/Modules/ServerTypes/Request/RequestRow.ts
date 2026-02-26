import { fieldsProxy } from "@serenity-is/corelib";
import { RequestStatus } from "../Modules/Request.Request.RequestStatus";

export interface RequestRow {
    Id?: number;
    RequestId?: string;
    CreatedByUserId?: number;
    CustomerName?: string;
    InspirationName?: string;
    InspirationLinks?: string;
    FinalApplication?: string;
    TargetPricePoint?: number;
    RequestedVolumeMl?: number;
    NotesFromSales?: string;
    Status?: RequestStatus;
    CreatedOn?: string;
    UpdatedOn?: string;
    CreatedByUserUsername?: string;
}

export abstract class RequestRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'CustomerName';
    static readonly localTextPrefix = 'Request.Request';
    static readonly deletePermission = 'Request:General';
    static readonly insertPermission = 'Request:General';
    static readonly readPermission = 'Request:General';
    static readonly updatePermission = 'Request:General';

    static readonly Fields = fieldsProxy<RequestRow>();
}