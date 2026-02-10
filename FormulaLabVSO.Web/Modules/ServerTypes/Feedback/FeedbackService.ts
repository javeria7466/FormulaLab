import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { FeedbackRow } from "./FeedbackRow";

export namespace FeedbackService {
    export const baseUrl = 'Feedback/Feedback';

    export declare function Create(request: SaveRequest<FeedbackRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<FeedbackRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<FeedbackRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<FeedbackRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<FeedbackRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<FeedbackRow>>;

    export const Methods = {
        Create: "Feedback/Feedback/Create",
        Update: "Feedback/Feedback/Update",
        Delete: "Feedback/Feedback/Delete",
        Retrieve: "Feedback/Feedback/Retrieve",
        List: "Feedback/Feedback/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>FeedbackService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}