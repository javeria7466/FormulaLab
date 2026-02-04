import { SaveRequest, SaveResponse, ServiceOptions, DeleteRequest, DeleteResponse, RetrieveRequest, RetrieveResponse, ListRequest, ListResponse, serviceRequest } from '@serenity-is/corelib';
import { IngredientRow } from './IngredientRow';

export namespace IngredientService {
    export const baseUrl = 'Ingredient/Ingredient';

    export declare function Create(request: SaveRequest<IngredientRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<IngredientRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<IngredientRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<IngredientRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<IngredientRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<IngredientRow>>;

    export const Methods = {
        Create: "Ingredient/Ingredient/Create",
        Update: "Ingredient/Ingredient/Update",
        Delete: "Ingredient/Ingredient/Delete",
        Retrieve: "Ingredient/Ingredient/Retrieve",
        List: "Ingredient/Ingredient/List"
    } as const;

    [
        'Create', 
        'Update', 
        'Delete', 
        'Retrieve', 
        'List'
    ].forEach(x => {
        (<any>IngredientService)[x] = function (r, s, o) { 
            return serviceRequest(baseUrl + '/' + x, r, s, o); 
        };
    });
}