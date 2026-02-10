import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { IngredientStockRow } from "./IngredientStockRow";

export namespace IngredientStockService {
    export const baseUrl = 'IngredientStock/IngredientStock';

    export declare function Create(request: SaveRequest<IngredientStockRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<IngredientStockRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<IngredientStockRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<IngredientStockRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<IngredientStockRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<IngredientStockRow>>;

    export const Methods = {
        Create: "IngredientStock/IngredientStock/Create",
        Update: "IngredientStock/IngredientStock/Update",
        Delete: "IngredientStock/IngredientStock/Delete",
        Retrieve: "IngredientStock/IngredientStock/Retrieve",
        List: "IngredientStock/IngredientStock/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>IngredientStockService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}