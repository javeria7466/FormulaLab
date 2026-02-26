import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { SubFamilyRow } from "./SubFamilyRow";

export namespace SubFamilyService {
    export const baseUrl = 'Ingredient/SubFamily';

    export declare function Create(request: SaveRequest<SubFamilyRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<SubFamilyRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<SubFamilyRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<SubFamilyRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<SubFamilyRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<SubFamilyRow>>;

    export const Methods = {
        Create: "Ingredient/SubFamily/Create",
        Update: "Ingredient/SubFamily/Update",
        Delete: "Ingredient/SubFamily/Delete",
        Retrieve: "Ingredient/SubFamily/Retrieve",
        List: "Ingredient/SubFamily/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>SubFamilyService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}