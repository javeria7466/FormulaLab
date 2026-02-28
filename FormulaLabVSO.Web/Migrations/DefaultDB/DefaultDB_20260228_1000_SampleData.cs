//// DefaultDB_20260228_1000_SampleData.cs
//using DocumentFormat.OpenXml.Bibliography;
//using DocumentFormat.OpenXml.Spreadsheet;
//using FluentMigrator;
//using System;
//using static FormulaLabVSO.MVC.ESM.Modules.Ingredient;

//namespace FormulaLabVSO.Migrations.DefaultDB
//{
//    // Seed-only migration:
//    // - Assumes ALL tables already exist (Users/Roles/UserRoles + your domain tables)
//    // - Inserts deterministic sample data to simulate dashboard scenarios across RequestStatus
//    // - Uses IDENTITY_INSERT to keep stable IDs (so FKs are predictable)
//    // - Safe-ish: checks for existing rows by known GUIDs / tokens before inserting

//    [DefaultDB, MigrationKey(20260228_1000)]
//    public class DefaultDB_20260228_1000_SampleData : Migration
//    {
//        // Your enum (INT values must match exactly)
//        private static class RequestStatus
//        {
//            public const int Draft = 10;
//            public const int Submitted = 20;
//            public const int InProgress = 30;

//            public const int AwaitingFormula = 40;
//            public const int FormulaSubmitted = 50;

//            public const int PendingIngredients = 60;
//            public const int ReadyForLab = 70;
//            public const int LabWorkInProgress = 80;
//            public const int InternalQC = 90;

//            public const int SurveySent = 100;
//            public const int FeedbackReceived = 110;
//            public const int ReworkRequired = 120;

//            public const int Completed = 130;
//            public const int Cancelled = 140;
//            public const int Rejected = 150;
//        }

//        public override void Up()
//        {
//            // IMPORTANT:
//            // This migration does NOT create any tables.
//            // It only inserts sample data. Adjust user IDs if your system already has different IDs.

//            // If your environment uses different UserIds, update these constants:
//            const int USER_ADMIN = 1;
//            const int USER_SALES = 2;
//            const int USER_PERFUMER = 3;
//            const int USER_INVENTORY = 4;
//            const int USER_LAB = 5;
//            const int USER_QC = 6;     // optional (if not existing, change to admin)
//            const int USER_MANAGER = 7; // optional (if not existing, change to admin)

//            // If these users don't exist, you can either:
//            // - change IDs to ones that exist, OR
//            // - uncomment the "EnsureUserExists" inserts below (only if acceptable in your environment)
//            // EnsureUsersExist(USER_ADMIN, USER_SALES, USER_PERFUMER, USER_INVENTORY, USER_LAB, USER_QC, USER_MANAGER);
//            SeedUsersAndRoles();
//            SeedFamiliesIngredientsStock(USER_PERFUMER);
//            SeedRequestsFormulasSurveyFeedbackNotifications(
//                USER_SALES, USER_MANAGER, USER_PERFUMER, USER_INVENTORY, USER_LAB, USER_QC);

//        }

//        private void SeedUsersAndRoles()
//        {
//            // ─────────────────────────────────────────────
//            // ROLES
//            // IDs start from 2 (1 already taken)
//            // ─────────────────────────────────────────────
//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleId] = 2)
//BEGIN
//    SET IDENTITY_INSERT [Roles] ON;

//    INSERT INTO [Roles] ([RoleId],[RoleName])
//    VALUES
//        (2,'Sales'),
//        (3,'Manager'),
//        (4,'Perfumer'),
//        (5,'InventoryCustodian'),
//        (6,'LabTechnician'),
//        (7,'QualityControl');

//    SET IDENTITY_INSERT [Roles] OFF;
//END
//");

//            // ─────────────────────────────────────────────
//            // USERS
//            // IDs start from 2 (1 already taken)
//            // ─────────────────────────────────────────────
//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [UserId] = 2)
//BEGIN
//    SET IDENTITY_INSERT [Users] ON;

//    INSERT INTO [Users]
//    (
//        [UserId],
//        [Username],
//        [DisplayName],
//        [Email],
//        [Source],
//        [PasswordHash],
//        [PasswordSalt],
//        [InsertDate],
//        [InsertUserId],
//        [IsActive]
//    )
//    VALUES
//        (2,'sales.user','Ali (Sales)','ali.sales@demo.com','site','x','x',GETDATE(),1,1),
//        (3,'manager.user','Fatima (Manager)','fatima.manager@demo.com','site','x','x',GETDATE(),1,1),
//        (4,'perfumer.user','Mia (Perfumer)','mia.perf@demo.com','site','x','x',GETDATE(),1,1),
//        (5,'inventory.user','Sara (Inventory)','sara.inventory@demo.com','site','x','x',GETDATE(),1,1),
//        (6,'lab.user','Omar (Lab)','omar.lab@demo.com','site','x','x',GETDATE(),1,1),
//        (7,'qc.user','Yousef (QC)','yousef.qc@demo.com','site','x','x',GETDATE(),1,1);

//    SET IDENTITY_INSERT [Users] OFF;
//END
//");

//            // ─────────────────────────────────────────────
//            // USER ROLES
//            // Link users to roles
//            // ─────────────────────────────────────────────
//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [UserRoles] WHERE [UserId] = 2 AND [RoleId] = 2)
//BEGIN
//    SET IDENTITY_INSERT [UserRoles] ON;

//    INSERT INTO [UserRoles] ([UserRoleId],[UserId],[RoleId])
//    VALUES
//        (2,2,2), -- Sales
//        (3,3,3), -- Manager
//        (4,4,4), -- Perfumer
//        (5,5,5), -- Inventory
//        (6,6,6), -- Lab
//        (7,7,7); -- QC

//    SET IDENTITY_INSERT [UserRoles] OFF;
//END
//");
//        }

//        private void SeedFamiliesIngredientsStock(int createdByUserId)
//        {
//            // ─────────────────────────────────────────────────────────────────
//            // Families / SubFamilies / Ingredients / CodeMap / Stock
//            // Creates a stock-low scenario for dashboards (PendingIngredients)
//            // ─────────────────────────────────────────────────────────────────

//            // FAMILY (IDs fixed: 1..3) - insert only if not existing
//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [Family] WHERE [FamilyId] = '11111111-1111-1111-1111-111111111111')
//BEGIN
//    SET IDENTITY_INSERT [Family] ON;
//    INSERT INTO [Family] ([Id],[FamilyId],[FamilyName],[IsActive])
//    VALUES
//      (1,'11111111-1111-1111-1111-111111111111','Citrus',1),
//      (2,'22222222-2222-2222-2222-222222222222','Woody',1),
//      (3,'33333333-3333-3333-3333-333333333333','Floral',1);
//    SET IDENTITY_INSERT [Family] OFF;
//END
//");

//            // SUBFAMILY (IDs fixed: 1..3)
//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [SubFamily] WHERE [Id] IN (1,2,3))
//BEGIN
//    SET IDENTITY_INSERT [SubFamily] ON;
//    INSERT INTO [SubFamily] ([Id],[FamilyId],[SubFamilyName])
//    VALUES
//      (1,1,'Bergamot / Orange'),
//      (2,2,'Sandal / Cedar'),
//      (3,3,'Rose / Jasmine');
//    SET IDENTITY_INSERT [SubFamily] OFF;
//END
//");

//            // INGREDIENT (IDs fixed: 1..6)
//            Execute.Sql($@"
//IF NOT EXISTS (SELECT 1 FROM [Ingredient] WHERE [IngredientId] = 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1')
//BEGIN
//    SET IDENTITY_INSERT [Ingredient] ON;

//    INSERT INTO [Ingredient] ([Id],[IngredientId],[IngredientName],[FamilyId],[SubFamilyId],[CreatedByUserId])
//    VALUES
//      (1,'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1','Bergamot Oil',1,1,{createdByUserId}),
//      (2,'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2','Sweet Orange Oil',1,1,{createdByUserId}),
//      (3,'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1','Sandalwood Base',2,2,{createdByUserId}),
//      (4,'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2','Cedarwood Oil',2,2,{createdByUserId}),
//      (5,'cccccccc-cccc-cccc-cccc-ccccccccccc1','Jasmine Accord',3,3,{createdByUserId}),
//      (6,'cccccccc-cccc-cccc-cccc-ccccccccccc2','Rose Absolute',3,3,{createdByUserId});

//    SET IDENTITY_INSERT [Ingredient] OFF;
//END
//");

//            // CODE MAP (IDs fixed: 1..6)
//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [IngredientCodeMap] WHERE [IngredientCode] IN ('IC-001','IC-002','IC-010','IC-011','IC-019','IC-020'))
//BEGIN
//    SET IDENTITY_INSERT [IngredientCodeMap] ON;

//    INSERT INTO [IngredientCodeMap] ([CodeMapId],[IngredientCode],[IngredientId])
//    VALUES
//      (1,'IC-001',1),
//      (2,'IC-002',2),
//      (3,'IC-010',3),
//      (4,'IC-011',4),
//      (5,'IC-019',5),
//      (6,'IC-020',6);

//    SET IDENTITY_INSERT [IngredientCodeMap] OFF;
//END
//");

//            // STOCK (IDs fixed: 1..8) - includes LOW qty for IC-002 and IC-019
//            SeedIngredientStock();
//        }

//        private void SeedIngredientStock()
//        {
//            // Assumes Ingredient IDs 1..6 exist and IngredientCode values match IC-001..IC-020
//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [IngredientStock] WHERE [StockId] IN (1,2,3,4,5,6,7,8))
//BEGIN
//    SET IDENTITY_INSERT [IngredientStock] ON;

//    INSERT INTO [IngredientStock]
//    (
//        [StockId],
//        [IngredientId],
//        [IngredientCode],
//        [Barcode],
//        [BatchNo],
//        [Location],
//        [QtyOnHand],
//        [UoM],
//        [RealCostPerKg],
//        [InternalCostPerKg],
//        [ReceivedDate],
//        [ExpiryDate]
//    )
//    VALUES
//      -- Healthy stock
//      (1,1,'IC-001','BC-IC-001-B1001','B-1001','WH-A',55.500,'ml',130.000,120.000,DATEADD(day,-20,GETUTCDATE()),DATEADD(day,365,GETUTCDATE())),
//      (2,3,'IC-010','BC-IC-010-B2001','B-2001','WH-B',18.000,'ml',240.000,220.000,DATEADD(day,-35,GETUTCDATE()),DATEADD(day,540,GETUTCDATE())),
//      (3,4,'IC-011','BC-IC-011-B2002','B-2002','WH-B', 8.000,'ml',105.000, 90.000,DATEADD(day,-10,GETUTCDATE()),DATEADD(day,300,GETUTCDATE())),
//      (4,6,'IC-020','BC-IC-020-B3002','B-3002','WH-C',12.000,'ml',295.000,280.000,DATEADD(day,-5, GETUTCDATE()),DATEADD(day,420,GETUTCDATE())),

//      -- LOW stock (to trigger PendingIngredients)
//      (5,2,'IC-002','BC-IC-002-B1002','B-1002','WH-A', 1.250,'ml', 45.000, 35.000,DATEADD(day,-60,GETUTCDATE()),DATEADD(day,180,GETUTCDATE())),
//      (6,5,'IC-019','BC-IC-019-B3001','B-3001','WH-C', 0.500,'ml',280.000,260.000,DATEADD(day,-40,GETUTCDATE()),DATEADD(day, 60,GETUTCDATE())),

//      -- OUT of stock (edge case)
//      (7,2,'IC-002','BC-IC-002-B1003','B-1003','WH-D', 0.000,'ml', 45.000, 35.000,DATEADD(day,-15,GETUTCDATE()),DATEADD(day,120,GETUTCDATE())),

//      -- Expiring soon (for ""Expiry alerts"" dashboard widget)
//              (8, 1, 'IC-001', 'BC-IC-001-B1004', 'B-1004', 'WH-A', 4.000, 'ml', 130.000, 120.000, DATEADD(day, -90, GETUTCDATE()), DATEADD(day, 7, GETUTCDATE()));

//            SET IDENTITY_INSERT[IngredientStock] OFF;
//            END
//");
//}

//        private void SeedRequestsFormulasSurveyFeedbackNotifications(
//            int userSales,
//            int userManager,
//            int userPerfumer,
//            int userInventory,
//            int userLab,
//            int userQc)
//        {
//            // ─────────────────────────────────────────────────────────────────
//            // Requests: create one per major status for dashboard testing
//            // IDs fixed: 1001..1010
//            // ─────────────────────────────────────────────────────────────────

//            Execute.Sql($@"
//IF NOT EXISTS (SELECT 1 FROM [Request] WHERE [RequestId] = 'dddddddd-dddd-dddd-dddd-dddddddd1001')
//BEGIN
//    SET IDENTITY_INSERT [Request] ON;

//    INSERT INTO [Request] ([Id],[RequestId],[CustomerName],[Status],[CreatedByUserId],[CreatedOn])
//    VALUES
//      (1001,'dddddddd-dddd-dddd-dddd-dddddddd1001','ACME Trading',      {RequestStatus.Draft},            {userSales},     '2026-02-26T09:00:00'),
//      (1002,'dddddddd-dddd-dddd-dddd-dddddddd1002','GulfCo',            {RequestStatus.Submitted},        {userSales},     '2026-02-26T10:00:00'),
//      (1003,'dddddddd-dddd-dddd-dddd-dddddddd1003','Noon',              {RequestStatus.InProgress},       {userSales},     '2026-02-26T11:00:00'),
//      (1004,'dddddddd-dddd-dddd-dddd-dddddddd1004','Lulu',              {RequestStatus.AwaitingFormula},  {userSales},     '2026-02-26T12:00:00'),
//      (1005,'dddddddd-dddd-dddd-dddd-dddddddd1005','Zara',              {RequestStatus.FormulaSubmitted}, {userSales},     '2026-02-26T13:00:00'),
//      (1006,'dddddddd-dddd-dddd-dddd-dddddddd1006','IKEA',              {RequestStatus.PendingIngredients},{userSales},    '2026-02-26T14:00:00'),
//      (1007,'dddddddd-dddd-dddd-dddd-dddddddd1007','OSN',               {RequestStatus.ReadyForLab},      {userSales},     '2026-02-26T15:00:00'),
//      (1008,'dddddddd-dddd-dddd-dddd-dddddddd1008','Etisalat',          {RequestStatus.LabWorkInProgress},{userSales},     '2026-02-26T16:00:00'),
//      (1009,'dddddddd-dddd-dddd-dddd-dddddddd1009','ADNOC',             {RequestStatus.InternalQC},       {userSales},     '2026-02-26T17:00:00'),
//      (1010,'dddddddd-dddd-dddd-dddd-dddddddd1010','Carrefour',         {RequestStatus.SurveySent},       {userSales},     '2026-02-26T18:00:00'),
//      (1011,'dddddddd-dddd-dddd-dddd-dddddddd1011','Talabat',           {RequestStatus.FeedbackReceived}, {userSales},     '2026-02-26T19:00:00'),
//      (1012,'dddddddd-dddd-dddd-dddd-dddddddd1012','Majid Al Futtaim',  {RequestStatus.ReworkRequired},   {userSales},     '2026-02-26T20:00:00'),
//      (1013,'dddddddd-dddd-dddd-dddd-dddddddd1013','Amazon',            {RequestStatus.Completed},        {userSales},     '2026-02-26T21:00:00'),
//      (1014,'dddddddd-dddd-dddd-dddd-dddddddd1014','Careem',            {RequestStatus.Cancelled},        {userSales},     '2026-02-26T22:00:00'),
//      (1015,'dddddddd-dddd-dddd-dddd-dddddddd1015','Noon Food',         {RequestStatus.Rejected},         {userSales},     '2026-02-26T23:00:00');

//    SET IDENTITY_INSERT [Request] OFF;
//END
//");

//            // ─────────────────────────────────────────────────────────────────
//            // Formulas:
//            // - Multiple iterations for a few requests:
//            //   1006 PendingIngredients (v1..v3)
//            //   1012 ReworkRequired (v1..v4)
//            //   1013 Completed (v1..v2)
//            // IDs fixed: 5001+
//            // ─────────────────────────────────────────────────────────────────

//            Execute.Sql($@"
//IF NOT EXISTS (SELECT 1 FROM [Formula] WHERE [FormulaId] = 'eeeeeeee-eeee-eeee-eeee-eeeeeeee5001')
//BEGIN
//    SET IDENTITY_INSERT [Formula] ON;

//    -- Request 1006 (PendingIngredients): v1..v3
//    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[CreatedByUserId],[CreatedOn])
//    VALUES
//      (5001,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5001',1006,1,{userPerfumer},'2026-02-27T09:00:00'),
//      (5002,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5002',1006,2,{userPerfumer},'2026-02-27T12:00:00'),
//      (5003,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5003',1006,3,{userPerfumer},'2026-02-27T16:00:00');

//    -- Request 1012 (ReworkRequired): v1..v4
//    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[CreatedByUserId],[CreatedOn])
//    VALUES
//      (5010,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5010',1012,1,{userPerfumer},'2026-02-26T21:30:00'),
//      (5011,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5011',1012,2,{userPerfumer},'2026-02-27T10:30:00'),
//      (5012,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5012',1012,3,{userPerfumer},'2026-02-27T17:30:00'),
//      (5013,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5013',1012,4,{userPerfumer},'2026-02-28T09:30:00');

//    -- Request 1013 (Completed): v1..v2
//    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[CreatedByUserId],[CreatedOn])
//    VALUES
//      (5020,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5020',1013,1,{userPerfumer},'2026-02-26T22:00:00'),
//      (5021,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5021',1013,2,{userPerfumer},'2026-02-27T13:00:00');

//    -- Request 1010 (SurveySent): one formula
//    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[CreatedByUserId],[CreatedOn])
//    VALUES
//      (5030,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5030',1010,1,{userPerfumer},'2026-02-26T18:30:00');

//    -- Request 1011 (FeedbackReceived): one formula
//    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[CreatedByUserId],[CreatedOn])
//    VALUES
//      (5040,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5040',1011,1,{userPerfumer},'2026-02-26T19:30:00');

//    SET IDENTITY_INSERT [Formula] OFF;
//END
//");

//            // ─────────────────────────────────────────────────────────────────
//            // Survey + Feedback:
//            // - 1010 is SurveySent but NO feedback
//            // - 1011 has feedback received
//            // - 1012 rework required: feedback rating low
//            // IDs fixed: Survey 9001+, Feedback 9501+
//            // ─────────────────────────────────────────────────────────────────

//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [Survey] WHERE [SurveyUrlToken] IN ('SVY-CARREFOUR-1010','SVY-TALABAT-1011','SVY-MAF-1012'))
//BEGIN
//    SET IDENTITY_INSERT [Survey] ON;

//    INSERT INTO [Survey]
//    (
//        [Id],
//        [SurveyId],
//        [RequestId],
//        [FormulaId],
//        [SurveyUrlToken],
//        [NotesToDisclose],
//        [Status],
//        [SentOn],
//        [CreatedByUserId],
//        [CreatedOn]
//    )
//    VALUES
//      -- 1010: Survey Sent (Client Review) -> no feedback yet
//      (9001,'ffffffff-ffff-ffff-ffff-ffffffff9001',1010,5030,'SVY-CARREFOUR-1010',
//       'Please review scent longevity and projection over 6 hours.',
//       1, DATEADD(hour,-6,GETUTCDATE()), 2, DATEADD(hour,-8,GETUTCDATE())),

//      -- 1011: Feedback Received -> feedback row exists
//      (9002,'ffffffff-ffff-ffff-ffff-ffffffff9002',1011,5040,'SVY-TALABAT-1011',
//       'Focus on top notes balance and overall freshness.',
//       2, DATEADD(day,-1,GETUTCDATE()), 2, DATEADD(day,-1,GETUTCDATE())),

//      -- 1012: Rework Required -> poor rating drives rework
//      (9003,'ffffffff-ffff-ffff-ffff-ffffffff9003',1012,5010,'SVY-MAF-1012',
//       'Client is sensitive to sweetness; reduce vanilla feel.',
//       2, DATEADD(day,-2,GETUTCDATE()), 2, DATEADD(day,-2,GETUTCDATE()));

//    SET IDENTITY_INSERT [Survey] OFF;
//END
//");

//          Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [Feedback] WHERE [FeedbackId] IN ('abababab-abab-abab-abab-abababab9501','abababab-abab-abab-abab-abababab9502'))
//BEGIN
//    SET IDENTITY_INSERT [Feedback] ON;

//    -- 1011: good feedback (client approved)
//    INSERT INTO [Feedback]
//    (
//        [Id],
//        [FeedbackId],
//        [SurveyId],
//        [RequestId],
//        [SubmittedBy],
//        [FeedbackType],
//        [FeedbackText],
//        [AudioUrl],
//        [Rating],
//        [SubmittedOn]
//    )
//    VALUES
//    (
//        9501,
//        'abababab-abab-abab-abab-abababab9501',
//        9002,
//        1011,
//        'Client Contact - Talabat',
//        'Text',
//        'Nice freshness. Good performance. Minor tweak: slightly reduce sharp citrus at opening.',
//        NULL,
//        4,
//        '2026-02-27T14:30:00'
//    );

//    -- 1012: poor feedback -> rework required
//    INSERT INTO [Feedback]
//    (
//        [Id],
//        [FeedbackId],
//        [SurveyId],
//        [RequestId],
//        [SubmittedBy],
//        [FeedbackType],
//        [FeedbackText],
//        [AudioUrl],
//        [Rating],
//        [SubmittedOn]
//    )
//    VALUES
//    (
//        9502,
//        'abababab-abab-abab-abab-abababab9502',
//        9003,
//        1012,
//        'Client Contact - MAF',
//        'Text',
//        'Too sweet and heavy. Needs more freshness and less vanilla feel. Please rework and send v2.',
//        NULL,
//        1,
//        '2026-02-27T15:00:00'
//    );

//    SET IDENTITY_INSERT [Feedback] OFF;
//END
//");

//            // ─────────────────────────────────────────────────────────────────
//            // Notifications:
//            // - drive alert widgets + per-role dashboards
//            // IDs fixed: 8001+
//            // ─────────────────────────────────────────────────────────────────

//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [Notification] WHERE [Id] IN (8001,8002,8003,8004,8005,8006,8007,8008,8009,8010))
//BEGIN
//    SET IDENTITY_INSERT [Notification] ON;

//    INSERT INTO [Notification]
//    (
//        [Id],
//        [NotificationId],
//        [EventType],
//        [RequestId],
//        [ToUserId],
//        [Channel],
//        [Message],
//        [Status],
//        [SentOn],
//        [CreatedOn]
//    )
//    VALUES
//      -- Submitted -> manager (queued, not yet sent)
//      (8001,'99999999-0000-0000-0000-000000008001','RequestSubmitted',1002,7,'InApp',
//       'New request submitted. Please assign perfumer.','Queued',NULL,DATEADD(minute,-30,GETUTCDATE())),

//      -- AwaitingFormula -> perfumer (sent)
//      (8002,'99999999-0000-0000-0000-000000008002','AwaitingFormula',1004,3,'InApp',
//       'Request awaiting formula. Please start formulation.','Sent',DATEADD(hour,-6,GETUTCDATE()),DATEADD(hour,-6,GETUTCDATE())),

//      -- PendingIngredients -> inventory (sent)
//      (8003,'99999999-0000-0000-0000-000000008003','StockLow',1006,4,'InApp',
//       'Stock low / missing ingredients. Please replenish.','Sent',DATEADD(hour,-12,GETUTCDATE()),DATEADD(hour,-12,GETUTCDATE())),

//      -- PendingIngredients -> sales (sent)
//      (8004,'99999999-0000-0000-0000-000000008004','RequestBlocked',1006,2,'InApp',
//       'Request blocked: pending ingredients (stock low).','Sent',DATEADD(hour,-12,GETUTCDATE()),DATEADD(hour,-12,GETUTCDATE())),

//      -- ReadyForLab -> lab tech (sent)
//      (8005,'99999999-0000-0000-0000-000000008005','ReadyForLab',1007,5,'InApp',
//       'Ready for lab. Please execute work order.','Sent',DATEADD(hour,-18,GETUTCDATE()),DATEADD(hour,-18,GETUTCDATE())),

//      -- LabWorkInProgress -> manager (sent)
//      (8006,'99999999-0000-0000-0000-000000008006','LabStarted',1008,7,'InApp',
//       'Lab work started by technician.','Sent',DATEADD(hour,-16,GETUTCDATE()),DATEADD(hour,-16,GETUTCDATE())),

//      -- InternalQC -> QC (queued)
//      (8007,'99999999-0000-0000-0000-000000008007','InternalQC',1009,6,'InApp',
//       'Internal QC required before sending to client.','Queued',NULL,DATEADD(hour,-10,GETUTCDATE())),

//      -- SurveySent -> sales (sent)
//      (8008,'99999999-0000-0000-0000-000000008008','SurveySent',1010,2,'InApp',
//       'Survey sent to client. Awaiting feedback.','Sent',DATEADD(day,-1,GETUTCDATE()),DATEADD(day,-1,GETUTCDATE())),

//      -- FeedbackReceived -> sales (sent)
//      (8009,'99999999-0000-0000-0000-000000008009','FeedbackReceived',1011,2,'InApp',
//       'Feedback received from client.','Sent',DATEADD(hour,-20,GETUTCDATE()),DATEADD(hour,-20,GETUTCDATE())),

//      -- ReworkRequired -> perfumer (sent)
//      (8010,'99999999-0000-0000-0000-000000008010','ReworkRequired',1012,3,'InApp',
//       'Client feedback poor. Rework required (new formula version).','Sent',DATEADD(hour,-19,GETUTCDATE()),DATEADD(hour,-19,GETUTCDATE()));

//    SET IDENTITY_INSERT [Notification] OFF;
//END
//");

//            SeedFormulaLines();
//        }

//        private void SeedFormulaLines()
//        {
//            Execute.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM [FormulaLine] WHERE [Id] = 6001)
//BEGIN
//    SET IDENTITY_INSERT [FormulaLine] ON;

//    -- ===============================
//    -- Formula 5001 (v1 - Initial)
//    -- ===============================
//    INSERT INTO [FormulaLine]
//    (
//        [Id],
//        [FormulaLineId],
//        [FormulaId],
//        [IngredientCodeMapId],
//        [QtyFor100ml],
//        [NoteType],
//        [LineOrder]
//    )
//    VALUES
//      (6001,'11111111-0000-0000-0000-000000006001',5001,1,15.00,'Top',1),
//      (6002,'11111111-0000-0000-0000-000000006002',5001,2,10.00,'Top',2),
//      (6003,'11111111-0000-0000-0000-000000006003',5001,5,25.00,'Heart',3),
//      (6004,'11111111-0000-0000-0000-000000006004',5001,3,30.00,'Base',4),
//      (6005,'11111111-0000-0000-0000-000000006005',5001,4,20.00,'Base',5),

//    -- ===============================
//    -- Formula 5002 (v2 - Tweaked Citrus)
//    -- ===============================
//      (6010,'11111111-0000-0000-0000-000000006010',5002,1,20.00,'Top',1),
//      (6011,'11111111-0000-0000-0000-000000006011',5002,2,12.00,'Top',2),
//      (6012,'11111111-0000-0000-0000-000000006012',5002,5,23.00,'Heart',3),
//      (6013,'11111111-0000-0000-0000-000000006013',5002,3,28.00,'Base',4),
//      (6014,'11111111-0000-0000-0000-000000006014',5002,4,17.00,'Base',5),

//    -- ===============================
//    -- Formula 5003 (v3 - Reduced Sweetness)
//    -- ===============================
//      (6020,'11111111-0000-0000-0000-000000006020',5003,1,18.00,'Top',1),
//      (6021,'11111111-0000-0000-0000-000000006021',5003,2, 8.00,'Top',2),
//      (6022,'11111111-0000-0000-0000-000000006022',5003,5,20.00,'Heart',3),
//      (6023,'11111111-0000-0000-0000-000000006023',5003,3,32.00,'Base',4),
//      (6024,'11111111-0000-0000-0000-000000006024',5003,4,22.00,'Base',5),

//    -- ===============================
//    -- Formula 5010 (Rework v1)
//    -- ===============================
//      (6100,'22222222-0000-0000-0000-000000006100',5010,1,25.00,'Top',1),
//      (6101,'22222222-0000-0000-0000-000000006101',5010,5,30.00,'Heart',2),
//      (6102,'22222222-0000-0000-0000-000000006102',5010,3,35.00,'Base',3),

//    -- ===============================
//    -- Formula 5013 (Rework Final v4)
//    -- ===============================
//      (6110,'22222222-0000-0000-0000-000000006110',5013,1,18.00,'Top',1),
//      (6111,'22222222-0000-0000-0000-000000006111',5013,6,25.00,'Heart',2),
//      (6112,'22222222-0000-0000-0000-000000006112',5013,3,40.00,'Base',3),

//    -- ===============================
//    -- Completed Formula 5021
//    -- ===============================
//      (6200,'33333333-0000-0000-0000-000000006200',5021,1,15.00,'Top',1),
//      (6201,'33333333-0000-0000-0000-000000006201',5021,6,20.00,'Heart',2),
//      (6202,'33333333-0000-0000-0000-000000006202',5021,3,45.00,'Base',3);

//    SET IDENTITY_INSERT [FormulaLine] OFF;
//END
//");
//        }

//        // Optional helper if you want this migration to self-heal environments missing users.
//        // Keep commented if you strictly don't want to touch Users table.
//        /*
//        private void EnsureUsersExist(params int[] ids)
//        {
//            // implement only if needed (insert basic users if missing)
//        }
//        */

//        public override void Down()
//        {
//        }

//    }
//}