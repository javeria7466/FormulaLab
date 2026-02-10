import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { SurveyRow } from "./SurveyRow";

export namespace SurveyService {
    export const baseUrl = 'Survey/Survey';

    export declare function Create(request: SaveRequest<SurveyRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<SurveyRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<SurveyRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<SurveyRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<SurveyRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<SurveyRow>>;

    export const Methods = {
        Create: "Survey/Survey/Create",
        Update: "Survey/Survey/Update",
        Delete: "Survey/Survey/Delete",
        Retrieve: "Survey/Survey/Retrieve",
        List: "Survey/Survey/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>SurveyService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}