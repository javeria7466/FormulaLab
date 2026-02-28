namespace FormulaLabVSO.Modules.Request.Request;

[EnumKey("Request.RequestStatus")]
public enum RequestStatus
{
    // --- 1. INITIATION PHASE ---
    [Description("Draft")]
    Draft = 10,                     // Sales/User is still typing up the brief.

    [Description("Submitted (New)")]
    Submitted = 20,                 // Brief is finished and submitted to the lab queue.

    [Description("In Progress")]
    InProgress = 30,                // Manager has picked it up / assigned a Perfumer.

    // --- 2. FORMULATION PHASE ---
    [Description("Awaiting Formula")]
    AwaitingFormula = 40,           // Perfumer is currently designing the formula.

    [Description("Formula Submitted")]
    FormulaSubmitted = 50,          // Formula is finalized and ready for the next step.

    // --- 3. INVENTORY & LAB PHASE ---
    [Description("Pending Ingredients (Stock Low)")]
    PendingIngredients = 60,        // Formulation is done, but blocked by missing raw materials.

    [Description("Ready For Lab")]
    ReadyForLab = 70,               // Stock is verified, queued for the Lab Technician.

    [Description("Lab Work In Progress")]
    LabWorkInProgress = 80,         // Technician is actively compounding/mixing the sample.

    [Description("Internal Quality Control")]
    InternalQC = 90,                // (Added) Internal evaluator checks the scent against the brief before shipping.

    // --- 4. CLIENT REVIEW PHASE ---
    [Description("Survey Sent (Client Review)")]
    SurveySent = 100,               // Sample shipped and survey link generated/sent to client.

    [Description("Feedback Received")]
    FeedbackReceived = 110,         // Client has submitted the survey.

    [Description("Rework Required")]
    ReworkRequired = 120,           // (Added) Feedback was poor; sent back to the Perfumer for a new version.

    // --- 5. TERMINAL STATES ---
    [Description("Completed")]
    Completed = 130,                // Client approved the formula. Project success.

    [Description("Cancelled")]
    Cancelled = 140,                // The client or sales dropped the project before completion.

    [Description("Rejected")]
    Rejected = 150                  // Project failed (e.g., couldn't meet target price point or technical constraints).
}