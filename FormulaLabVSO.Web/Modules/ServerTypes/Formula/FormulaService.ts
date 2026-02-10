import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { FormulaRow } from "./FormulaRow";

export namespace FormulaService {
    export const baseUrl = 'Formula/Formula';

    export declare function Create(request: SaveRequest<FormulaRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<FormulaRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<FormulaRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<FormulaRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<FormulaRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<FormulaRow>>;

    export const Methods = {
        Create: "Formula/Formula/Create",
        Update: "Formula/Formula/Update",
        Delete: "Formula/Formula/Delete",
        Retrieve: "Formula/Formula/Retrieve",
        List: "Formula/Formula/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>FormulaService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}