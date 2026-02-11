import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { WorkOrderLineRow } from "./WorkOrderLineRow";

export namespace WorkOrderLineService {
    export const baseUrl = 'WorkOrderLine/WorkOrderLine';

    export declare function Create(request: SaveRequest<WorkOrderLineRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<WorkOrderLineRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<WorkOrderLineRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<WorkOrderLineRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<WorkOrderLineRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<WorkOrderLineRow>>;

    export const Methods = {
        Create: "WorkOrderLine/WorkOrderLine/Create",
        Update: "WorkOrderLine/WorkOrderLine/Update",
        Delete: "WorkOrderLine/WorkOrderLine/Delete",
        Retrieve: "WorkOrderLine/WorkOrderLine/Retrieve",
        List: "WorkOrderLine/WorkOrderLine/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>WorkOrderLineService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}