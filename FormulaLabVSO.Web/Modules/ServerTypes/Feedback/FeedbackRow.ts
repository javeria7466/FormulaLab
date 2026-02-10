import { fieldsProxy } from "@serenity-is/corelib";

export interface FeedbackRow {
    Id?: number;
    FeedbackId?: string;
    SurveyId?: number;
    RequestId?: number;
    SubmittedBy?: string;
    FeedbackType?: string;
    FeedbackText?: string;
    AudioUrl?: string;
    Rating?: number;
    SubmittedOn?: string;
    SurveyUrlToken?: string;
    RequestCustomerName?: string;
}

export abstract class FeedbackRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'SubmittedBy';
    static readonly localTextPrefix = 'Feedback.Feedback';
    static readonly deletePermission = 'Feedback:General';
    static readonly insertPermission = 'Feedback:General';
    static readonly readPermission = 'Feedback:General';
    static readonly updatePermission = 'Feedback:General';

    static readonly Fields = fieldsProxy<FeedbackRow>();
}