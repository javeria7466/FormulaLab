import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { IngredientStockRow } from "./IngredientStockRow";

export namespace IngredientStockService {
    export const baseUrl = 'Ingredient/IngredientStock';

    export declare function Create(request: SaveRequest<IngredientStockRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<IngredientStockRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<IngredientStockRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<IngredientStockRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<IngredientStockRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<IngredientStockRow>>;

    export const Methods = {
        Create: "Ingredient/IngredientStock/Create",
        Update: "Ingredient/IngredientStock/Update",
        Delete: "Ingredient/IngredientStock/Delete",
        Retrieve: "Ingredient/IngredientStock/Retrieve",
        List: "Ingredient/IngredientStock/List"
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