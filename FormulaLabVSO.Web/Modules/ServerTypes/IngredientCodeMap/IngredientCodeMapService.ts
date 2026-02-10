import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { IngredientCodeMapRow } from "./IngredientCodeMapRow";

export namespace IngredientCodeMapService {
    export const baseUrl = 'IngredientCodeMap/IngredientCodeMap';

    export declare function Create(request: SaveRequest<IngredientCodeMapRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<IngredientCodeMapRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<IngredientCodeMapRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<IngredientCodeMapRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<IngredientCodeMapRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<IngredientCodeMapRow>>;

    export const Methods = {
        Create: "IngredientCodeMap/IngredientCodeMap/Create",
        Update: "IngredientCodeMap/IngredientCodeMap/Update",
        Delete: "IngredientCodeMap/IngredientCodeMap/Delete",
        Retrieve: "IngredientCodeMap/IngredientCodeMap/Retrieve",
        List: "IngredientCodeMap/IngredientCodeMap/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>IngredientCodeMapService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}