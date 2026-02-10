import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { FormulaLineRow } from "./FormulaLineRow";

export namespace FormulaLineService {
    export const baseUrl = 'FormulaLine/FormulaLine';

    export declare function Create(request: SaveRequest<FormulaLineRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<FormulaLineRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<FormulaLineRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<FormulaLineRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<FormulaLineRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<FormulaLineRow>>;

    export const Methods = {
        Create: "FormulaLine/FormulaLine/Create",
        Update: "FormulaLine/FormulaLine/Update",
        Delete: "FormulaLine/FormulaLine/Delete",
        Retrieve: "FormulaLine/FormulaLine/Retrieve",
        List: "FormulaLine/FormulaLine/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>FormulaLineService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}