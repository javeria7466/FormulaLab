import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { WorkOrderRow } from "./WorkOrderRow";

export namespace WorkOrderService {
    export const baseUrl = 'WorkOrder/WorkOrder';

    export declare function Create(request: SaveRequest<WorkOrderRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<WorkOrderRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<WorkOrderRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<WorkOrderRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<WorkOrderRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<WorkOrderRow>>;

    export const Methods = {
        Create: "WorkOrder/WorkOrder/Create",
        Update: "WorkOrder/WorkOrder/Update",
        Delete: "WorkOrder/WorkOrder/Delete",
        Retrieve: "WorkOrder/WorkOrder/Retrieve",
        List: "WorkOrder/WorkOrder/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>WorkOrderService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}