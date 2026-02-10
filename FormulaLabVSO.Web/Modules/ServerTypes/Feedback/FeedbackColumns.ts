import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { FeedbackRow } from "./FeedbackRow";

export interface FeedbackColumns {
    Id: Column<FeedbackRow>;
    FeedbackId: Column<FeedbackRow>;
    SurveyUrlToken: Column<FeedbackRow>;
    RequestCustomerName: Column<FeedbackRow>;
    SubmittedBy: Column<FeedbackRow>;
    FeedbackType: Column<FeedbackRow>;
    FeedbackText: Column<FeedbackRow>;
    AudioUrl: Column<FeedbackRow>;
    Rating: Column<FeedbackRow>;
    SubmittedOn: Column<FeedbackRow>;
}

export class FeedbackColumns extends ColumnsBase<FeedbackRow> {
    static readonly columnsKey = 'Feedback.Feedback';
    static readonly Fields = fieldsProxy<FeedbackColumns>();
}