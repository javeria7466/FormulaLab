import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { RequestStatus } from "../Modules/Request.Request.RequestStatus";
import { RequestRow } from "./RequestRow";

export interface RequestColumns {
    Id: Column<RequestRow>;
    RequestId: Column<RequestRow>;
    CreatedByUserUsername: Column<RequestRow>;
    CustomerName: Column<RequestRow>;
    InspirationName: Column<RequestRow>;
    InspirationLinks: Column<RequestRow>;
    FinalApplication: Column<RequestRow>;
    TargetPricePoint: Column<RequestRow>;
    RequestedVolumeMl: Column<RequestRow>;
    NotesFromSales: Column<RequestRow>;
    Status: Column<RequestRow>;
    CreatedOn: Column<RequestRow>;
    UpdatedOn: Column<RequestRow>;
}

export class RequestColumns extends ColumnsBase<RequestRow> {
    static readonly columnsKey = 'Request.Request';
    static readonly Fields = fieldsProxy<RequestColumns>();
}

[RequestStatus]; // referenced types