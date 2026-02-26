import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { FamilyRow } from "./FamilyRow";

export namespace FamilyService {
    export const baseUrl = 'Ingredient/Family';

    export declare function Create(request: SaveRequest<FamilyRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<FamilyRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<FamilyRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<FamilyRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<FamilyRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<FamilyRow>>;

    export const Methods = {
        Create: "Ingredient/Family/Create",
        Update: "Ingredient/Family/Update",
        Delete: "Ingredient/Family/Delete",
        Retrieve: "Ingredient/Family/Retrieve",
        List: "Ingredient/Family/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>FamilyService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}