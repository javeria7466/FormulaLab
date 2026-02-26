import { DateEditor, EnumEditor, initFormType, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor, TextAreaEditor } from "@serenity-is/corelib";
import { NotificationStatus } from "../Modules/Notification.Notification.NotificationStatus";

export interface NotificationForm {
    EventType: StringEditor;
    RequestId: ServiceLookupEditor;
    ToUserId: LookupEditor;
    Channel: StringEditor;
    Message: TextAreaEditor;
    Status: EnumEditor;
    SentOn: DateEditor;
}

export class NotificationForm extends PrefixedContext {
    static readonly formKey = 'Notification.Notification';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!NotificationForm.init) {
            NotificationForm.init = true;

            var w0 = StringEditor;
            var w1 = ServiceLookupEditor;
            var w2 = LookupEditor;
            var w3 = TextAreaEditor;
            var w4 = EnumEditor;
            var w5 = DateEditor;

            initFormType(NotificationForm, [
                'EventType', w0,
                'RequestId', w1,
                'ToUserId', w2,
                'Channel', w0,
                'Message', w3,
                'Status', w4,
                'SentOn', w5
            ]);
        }
    }
}

[NotificationStatus]; // referenced types