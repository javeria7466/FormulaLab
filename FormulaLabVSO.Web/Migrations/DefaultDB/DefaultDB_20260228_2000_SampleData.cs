// DefaultDB_20260228_2000_SampleData.cs
// Seed-only migration:
// - Assumes ALL tables already exist (Users/Roles/UserRoles + domain tables)
// - Inserts deterministic sample data to simulate dashboards across Request/Formula/Survey/WorkOrder lifecycles
// - Uses IDENTITY_INSERT for stable IDs (predictable FKs)
// - Idempotent-ish: checks for known GUIDs/IDs/tokens before inserting
//
// IMPORTANT:
// - This seed expects Status columns to be INT (see DefaultDB_20260224_2000_StatusToInt).
// - If your environment already has different UserIds, update the constants below.

using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB
{
    [DefaultDB, MigrationKey(20260228_2000)]
    public class DefaultDB_20260228_2000_SampleData : Migration
    {
        // Your enum (INT values must match exactly)
        private static class RequestStatus
        {
            public const int Draft = 10;
            public const int Submitted = 20;
            public const int InProgress = 30;

            public const int AwaitingFormula = 40;
            public const int FormulaSubmitted = 50;

            public const int PendingIngredients = 60;
            public const int ReadyForLab = 70;
            public const int LabWorkInProgress = 80;
            public const int InternalQC = 90;

            public const int SurveySent = 100;
            public const int FeedbackReceived = 110;
            public const int ReworkRequired = 120;

            public const int Completed = 130;
            public const int Cancelled = 140;
            public const int Rejected = 150;
        }

        // Work order status (simple)
        private static class WorkOrderStatus
        {
            public const int Draft = 10;
            public const int Assigned = 20;
            public const int InProgress = 30;
            public const int Completed = 40;
            public const int Cancelled = 50;
        }

        //private static class NotificationStatus
        //{
        //    public const int Queued = 1;
        //    public const int Sent = 2;
        //    public const int Failed = 3;

        //}

        public override void Up()
        {
            // If your environment uses different UserIds, update these constants:
            const int USER_ADMIN = 1;
            const int USER_SALES = 2;
            const int USER_MANAGER = 3;
            const int USER_PERFUMER = 4;
            const int USER_INVENTORY = 5;
            const int USER_LAB = 6;
            const int USER_QC = 7;

            SeedUsersAndRoles(USER_ADMIN);
            SeedFamiliesSubFamiliesIngredients(USER_PERFUMER);
            SeedIngredientCodeMap();
            SeedIngredientStock();

            SeedRequests(USER_SALES);
            SeedFormulas(USER_PERFUMER);

            SeedFormulaLines();
            SeedWorkOrders(USER_LAB, USER_MANAGER);
            SeedWorkOrderLines(USER_LAB);

            SeedSurveyAndFeedback(USER_SALES);
            SeedNotifications(USER_SALES, USER_MANAGER, USER_PERFUMER, USER_INVENTORY, USER_LAB, USER_QC);
        }

        private void SeedUsersAndRoles(int createdByUserId)
        {
            // Roles
            Execute.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleId] = 2)
BEGIN
    SET IDENTITY_INSERT [Roles] ON;

    INSERT INTO [Roles] ([RoleId],[RoleName])
    VALUES
        (2,'Sales'),
        (3,'Manager'),
        (4,'Perfumer'),
        (5,'InventoryCustodian'),
        (6,'LabTechnician'),
        (7,'QualityControl');

    SET IDENTITY_INSERT [Roles] OFF;
END
");

            // Users (stable IDs 2..7)
            Execute.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [UserId] = 2)
BEGIN
    SET IDENTITY_INSERT [Users] ON;

    INSERT INTO [Users]
    (
        [UserId],
        [Username],
        [DisplayName],
        [Email],
        [Source],
        [PasswordHash],
        [PasswordSalt],
        [InsertDate],
        [InsertUserId],
        [IsActive]
    )
    VALUES
        (2,'sales.user','Ali (Sales)','ali.sales@demo.com','site','x','x',GETDATE(),{createdByUserId},1),
        (3,'manager.user','Fatima (Manager)','fatima.manager@demo.com','site','x','x',GETDATE(),{createdByUserId},1),
        (4,'perfumer.user','Mia (Perfumer)','mia.perf@demo.com','site','x','x',GETDATE(),{createdByUserId},1),
        (5,'inventory.user','Sara (Inventory)','sara.inventory@demo.com','site','x','x',GETDATE(),{createdByUserId},1),
        (6,'lab.user','Omar (Lab)','omar.lab@demo.com','site','x','x',GETDATE(),{createdByUserId},1),
        (7,'qc.user','Yousef (QC)','yousef.qc@demo.com','site','x','x',GETDATE(),{createdByUserId},1);

    SET IDENTITY_INSERT [Users] OFF;
END
");

            // UserRoles
            Execute.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [UserRoles] WHERE [UserId] = 2 AND [RoleId] = 2)
BEGIN
    SET IDENTITY_INSERT [UserRoles] ON;

    INSERT INTO [UserRoles] ([UserRoleId],[UserId],[RoleId])
    VALUES
        (2,2,2), -- Sales
        (3,3,3), -- Manager
        (4,4,4), -- Perfumer
        (5,5,5), -- Inventory
        (6,6,6), -- Lab
        (7,7,7); -- QC

    SET IDENTITY_INSERT [UserRoles] OFF;
END
");
        }

        private void SeedFamiliesSubFamiliesIngredients(int createdByUserId)
        {
            // Family (stable IDs 1..3)
            Execute.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Family] WHERE [FamilyId] = '11111111-1111-1111-1111-111111111111')
BEGIN
    SET IDENTITY_INSERT [Family] ON;

    INSERT INTO [Family] ([Id],[FamilyId],[FamilyName],[IsActive],[CreatedOn])
    VALUES
      (1,'11111111-1111-1111-1111-111111111111','Citrus',1,DATEADD(day,-90,GETUTCDATE())),
      (2,'22222222-2222-2222-2222-222222222222','Woody',1,DATEADD(day,-90,GETUTCDATE())),
      (3,'33333333-3333-3333-3333-333333333333','Floral',1,DATEADD(day,-90,GETUTCDATE()));

    SET IDENTITY_INSERT [Family] OFF;
END
");

            // SubFamily (stable IDs 1..6)
            Execute.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [SubFamily] WHERE [Id] IN (1,2,3,4,5,6))
BEGIN
    SET IDENTITY_INSERT [SubFamily] ON;

    INSERT INTO [SubFamily] ([Id],[SubFamilyId],[FamilyId],[SubFamilyName],[IsActive],[CreatedOn])
    VALUES
      (1,'44444444-4444-4444-4444-444444444441',1,'Bergamot / Orange',1,DATEADD(day,-85,GETUTCDATE())),
      (2,'44444444-4444-4444-4444-444444444442',2,'Sandal / Cedar',1,DATEADD(day,-85,GETUTCDATE())),
      (3,'44444444-4444-4444-4444-444444444443',3,'Rose / Jasmine',1,DATEADD(day,-85,GETUTCDATE())),
      (4,'44444444-4444-4444-4444-444444444444',1,'Lemon / Grapefruit',1,DATEADD(day,-85,GETUTCDATE())),
      (5,'44444444-4444-4444-4444-444444444445',2,'Amber / Musk',1,DATEADD(day,-85,GETUTCDATE())),
      (6,'44444444-4444-4444-4444-444444444446',3,'White Flowers',1,DATEADD(day,-85,GETUTCDATE()));

    SET IDENTITY_INSERT [SubFamily] OFF;
END
");

            // Ingredient (stable IDs 1..10)
            Execute.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [Ingredient] WHERE [IngredientId] = 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1')
BEGIN
    SET IDENTITY_INSERT [Ingredient] ON;

    INSERT INTO [Ingredient]
    (
        [Id],
        [IngredientId],
        [IngredientName],
        [CASNumber],
        [FamilyId],
        [SubFamilyId],
        [Origin],
        [SupplierName],
        [IngredientType],
        [IsActive],
        [CreatedOn],
        [CreatedByUserId]
    )
    VALUES
      (1,'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1','Bergamot Oil','8007-75-8',1,1,'Italy','Demo Aromatics','Essential Oil',1,DATEADD(day,-80,GETUTCDATE()),{createdByUserId}),
      (2,'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2','Sweet Orange Oil','8008-57-9',1,1,'Brazil','Demo Aromatics','Essential Oil',1,DATEADD(day,-80,GETUTCDATE()),{createdByUserId}),
      (3,'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1','Sandalwood Base','N/A',2,2,'India','BaseWorks','Base',1,DATEADD(day,-80,GETUTCDATE()),{createdByUserId}),
      (4,'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2','Cedarwood Oil','8000-27-9',2,2,'USA','Wood&Co','Essential Oil',1,DATEADD(day,-80,GETUTCDATE()),{createdByUserId}),
      (5,'cccccccc-cccc-cccc-cccc-ccccccccccc1','Jasmine Accord','N/A',3,6,'France','AccordLab','Accord',1,DATEADD(day,-80,GETUTCDATE()),{createdByUserId}),
      (6,'cccccccc-cccc-cccc-cccc-ccccccccccc2','Rose Absolute','8007-01-0',3,3,'Bulgaria','FloraSource','Absolute',1,DATEADD(day,-80,GETUTCDATE()),{createdByUserId}),
      (7,'dddddddd-dddd-dddd-dddd-ddddddddddd1','Grapefruit Oil','8016-20-4',1,4,'USA','Demo Aromatics','Essential Oil',1,DATEADD(day,-75,GETUTCDATE()),{createdByUserId}),
      (8,'dddddddd-dddd-dddd-dddd-ddddddddddd2','Lemon Oil','8008-56-8',1,4,'Spain','Demo Aromatics','Essential Oil',1,DATEADD(day,-75,GETUTCDATE()),{createdByUserId}),
      (9,'eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1','White Musk','N/A',2,5,'UAE','Fixative House','Fixative',1,DATEADD(day,-70,GETUTCDATE()),{createdByUserId}),
      (10,'eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2','Amber Accord','N/A',2,5,'UK','Fixative House','Accord',1,DATEADD(day,-70,GETUTCDATE()),{createdByUserId});

    SET IDENTITY_INSERT [Ingredient] OFF;
END
");
        }

        private void SeedIngredientCodeMap()
        {
            // Code map (stable IDs 1..10)
            Execute.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [IngredientCodeMap] WHERE [IngredientCode] IN ('IC-001','IC-002','IC-010','IC-011','IC-019','IC-020','IC-030','IC-031','IC-040','IC-041'))
BEGIN
    SET IDENTITY_INSERT [IngredientCodeMap] ON;

    INSERT INTO [IngredientCodeMap] ([CodeMapId],[IngredientCode],[IngredientId],[IsActive],[CreatedOn])
    VALUES
      (1,'IC-001',1,1,DATEADD(day,-60,GETUTCDATE())),
      (2,'IC-002',2,1,DATEADD(day,-60,GETUTCDATE())),
      (3,'IC-010',3,1,DATEADD(day,-60,GETUTCDATE())),
      (4,'IC-011',4,1,DATEADD(day,-60,GETUTCDATE())),
      (5,'IC-019',5,1,DATEADD(day,-60,GETUTCDATE())),
      (6,'IC-020',6,1,DATEADD(day,-60,GETUTCDATE())),
      (7,'IC-030',7,1,DATEADD(day,-60,GETUTCDATE())),
      (8,'IC-031',8,1,DATEADD(day,-60,GETUTCDATE())),
      (9,'IC-040',9,1,DATEADD(day,-60,GETUTCDATE())),
      (10,'IC-041',10,1,DATEADD(day,-60,GETUTCDATE()));

    SET IDENTITY_INSERT [IngredientCodeMap] OFF;
END
");
        }

        private void SeedIngredientStock()
        {
            // Stock (stable IDs 1..12)
            // Includes: low stock, out of stock, expiring soon, and healthy stock across multiple locations.
            Execute.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [IngredientStock] WHERE [StockId] IN (1,2,3,4,5,6,7,8,9,10,11,12))
BEGIN
    SET IDENTITY_INSERT [IngredientStock] ON;

    INSERT INTO [IngredientStock]
    (
        [StockId],
        [IngredientId],
        [IngredientCode],
        [Barcode],
        [BatchNo],
        [Location],
        [QtyOnHand],
        [UoM],
        [RealCostPerKg],
        [InternalCostPerKg],
        [ReceivedDate],
        [ExpiryDate]
    )
    VALUES
      -- Healthy stock
      (1,1,'IC-001','BC-IC-001-B1001','B-1001','WH-A',55.500,'ml',130.00,120.00,DATEADD(day,-20,GETUTCDATE()),DATEADD(day,365,GETUTCDATE())),
      (2,3,'IC-010','BC-IC-010-B2001','B-2001','WH-B',18.000,'ml',240.00,220.00,DATEADD(day,-35,GETUTCDATE()),DATEADD(day,540,GETUTCDATE())),
      (3,4,'IC-011','BC-IC-011-B2002','B-2002','WH-B', 8.000,'ml',105.00, 90.00,DATEADD(day,-10,GETUTCDATE()),DATEADD(day,300,GETUTCDATE())),
      (4,6,'IC-020','BC-IC-020-B3002','B-3002','WH-C',12.000,'ml',295.00,280.00,DATEADD(day,-5, GETUTCDATE()),DATEADD(day,420,GETUTCDATE())),
      (9,7,'IC-030','BC-IC-030-B4001','B-4001','WH-A',22.000,'ml', 60.00, 48.00,DATEADD(day,-12,GETUTCDATE()),DATEADD(day,240,GETUTCDATE())),
      (10,8,'IC-031','BC-IC-031-B4002','B-4002','WH-A',14.000,'ml', 55.00, 44.00,DATEADD(day,-12,GETUTCDATE()),DATEADD(day,240,GETUTCDATE())),
      (11,9,'IC-040','BC-IC-040-B5001','B-5001','WH-D',30.000,'ml',180.00,160.00,DATEADD(day,-25,GETUTCDATE()),DATEADD(day,600,GETUTCDATE())),
      (12,10,'IC-041','BC-IC-041-B5002','B-5002','WH-D',16.000,'ml',210.00,190.00,DATEADD(day,-25,GETUTCDATE()),DATEADD(day,600,GETUTCDATE())),

      -- LOW stock (to trigger PendingIngredients)
      (5,2,'IC-002','BC-IC-002-B1002','B-1002','WH-A', 1.250,'ml', 45.00, 35.00,DATEADD(day,-60,GETUTCDATE()),DATEADD(day,180,GETUTCDATE())),
      (6,5,'IC-019','BC-IC-019-B3001','B-3001','WH-C', 0.500,'ml',280.00,260.00,DATEADD(day,-40,GETUTCDATE()),DATEADD(day, 60,GETUTCDATE())),

      -- OUT of stock (edge case)
      (7,2,'IC-002','BC-IC-002-B1003','B-1003','WH-D', 0.000,'ml', 45.00, 35.00,DATEADD(day,-15,GETUTCDATE()),DATEADD(day,120,GETUTCDATE())),

      -- Expiring soon (expiry alerts widget)
      (8,1,'IC-001','BC-IC-001-B1004','B-1004','WH-A', 4.000,'ml',130.00,120.00,DATEADD(day,-90,GETUTCDATE()),DATEADD(day,7,GETUTCDATE()));

    SET IDENTITY_INSERT [IngredientStock] OFF;
END
");
        }

        private void SeedRequests(int userSales)
        {
            // Requests (stable IDs 1001..1016) with meaningful columns set.
            Execute.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [Request] WHERE [RequestId] = 'dddddddd-dddd-dddd-dddd-dddddddd1001')
BEGIN
    SET IDENTITY_INSERT [Request] ON;

    INSERT INTO [Request]
    (
        [Id],
        [RequestId],
        [CreatedByUserId],
        [CustomerName],
        [InspirationName],
        [InspirationLinks],
        [FinalApplication],
        [TargetPricePoint],
        [RequestedVolumeML],
        [NotesFromSales],
        [Status],
        [CreatedOn],
        [UpdatedOn]
    )
    VALUES
      (1001,'dddddddd-dddd-dddd-dddd-dddddddd1001',{userSales},'ACME Trading',
       'Mediterranean Citrus','https://example.com/ref/citrus-01;https://example.com/ref/citrus-02',
       'Body Mist / Summer','3.50',250.00,'Draft for internal review (waiting customer brief sign-off).',{RequestStatus.Draft},
       '2026-02-26T09:00:00','2026-02-26T09:10:00'),

      (1002,'dddddddd-dddd-dddd-dddd-dddddddd1002',{userSales},'GulfCo',
       'Fresh Laundry','https://example.com/ref/laundry-01',
       'Laundry Detergent','2.10',1000.00,'Submitted. Needs assignment to perfumer.',{RequestStatus.Submitted},
       '2026-02-26T10:00:00','2026-02-26T10:05:00'),

      (1003,'dddddddd-dddd-dddd-dddd-dddddddd1003',{userSales},'Noon',
       'Woody Amber','https://example.com/ref/woody-amber',
       'Home Diffuser','4.25',500.00,'In progress: aligning on target price and stability.',{RequestStatus.InProgress},
       '2026-02-26T11:00:00','2026-02-26T12:15:00'),

      (1004,'dddddddd-dddd-dddd-dddd-dddddddd1004',{userSales},'Lulu',
       'Citrus + Jasmine Lift','https://example.com/ref/floral-fresh',
       'Shampoo','2.90',800.00,'Awaiting formula: prioritize clean top note.',{RequestStatus.AwaitingFormula},
       '2026-02-26T12:00:00','2026-02-26T12:30:00'),

      (1005,'dddddddd-dddd-dddd-dddd-dddddddd1005',{userSales},'Zara',
       'Soft Rose Musk','https://example.com/ref/rose-musk',
       'Body Lotion','3.80',600.00,'Formula submitted to customer.',{RequestStatus.FormulaSubmitted},
       '2026-02-26T13:00:00','2026-02-27T09:00:00'),

      (1006,'dddddddd-dddd-dddd-dddd-dddddddd1006',{userSales},'IKEA',
       'Citrus Wood','https://example.com/ref/citrus-wood',
       'Room Spray','2.50',1200.00,'Blocked: IC-002 + IC-019 low/out. Inventory to replenish.',{RequestStatus.PendingIngredients},
       '2026-02-26T14:00:00','2026-02-27T08:00:00'),

      (1007,'dddddddd-dddd-dddd-dddd-dddddddd1007',{userSales},'OSN',
       'Fresh Citrus','https://example.com/ref/citrus-tv',
       'Air Freshener','2.70',1500.00,'Ready for lab: run first pilot batch.',{RequestStatus.ReadyForLab},
       '2026-02-26T15:00:00','2026-02-27T09:30:00'),

      (1008,'dddddddd-dddd-dddd-dddd-dddddddd1008',{userSales},'Etisalat',
       'Cedar Grapefruit','https://example.com/ref/cedar-grapefruit',
       'Car Perfume','4.10',400.00,'Lab work in progress: mixing and stability prep.',{RequestStatus.LabWorkInProgress},
       '2026-02-26T16:00:00','2026-02-27T12:00:00'),

      (1009,'dddddddd-dddd-dddd-dddd-dddddddd1009',{userSales},'ADNOC',
       'Sandal Rose','https://example.com/ref/sandal-rose',
       'Premium Diffuser','6.50',300.00,'Internal QC required before customer shipment.',{RequestStatus.InternalQC},
       '2026-02-26T17:00:00','2026-02-27T15:10:00'),

      (1010,'dddddddd-dddd-dddd-dddd-dddddddd1010',{userSales},'Carrefour',
       'Clean Citrus','https://example.com/ref/clean-citrus',
       'Hand Soap','2.20',900.00,'Survey sent. Awaiting feedback.',{RequestStatus.SurveySent},
       '2026-02-26T18:00:00','2026-02-27T10:00:00'),

      (1011,'dddddddd-dddd-dddd-dddd-dddddddd1011',{userSales},'Talabat',
       'Fresh Floral','https://example.com/ref/fresh-floral',
       'Fabric Spray','3.10',700.00,'Feedback received. Minor top note tweak requested.',{RequestStatus.FeedbackReceived},
       '2026-02-26T19:00:00','2026-02-27T14:35:00'),

      (1012,'dddddddd-dddd-dddd-dddd-dddddddd1012',{userSales},'Majid Al Futtaim',
       'Gourmand Fresh','https://example.com/ref/gourmand-fresh',
       'Body Spray','3.30',800.00,'Rework required based on low rating.',{RequestStatus.ReworkRequired},
       '2026-02-26T20:00:00','2026-02-28T09:45:00'),

      (1013,'dddddddd-dddd-dddd-dddd-dddddddd1013',{userSales},'Amazon',
       'Cedar Musk','https://example.com/ref/cedar-musk',
       'Deodorant','2.85',1000.00,'Completed: customer approved v2.',{RequestStatus.Completed},
       '2026-02-26T21:00:00','2026-02-27T13:30:00'),

      (1014,'dddddddd-dddd-dddd-dddd-dddddddd1014',{userSales},'Careem',
       'Citrus Splash','https://example.com/ref/citrus-splash',
       'Room Freshener','2.40',700.00,'Cancelled by customer due to timeline.',{RequestStatus.Cancelled},
       '2026-02-26T22:00:00','2026-02-27T08:05:00'),

      (1015,'dddddddd-dddd-dddd-dddd-dddddddd1015',{userSales},'Noon Food',
       'Herbal Citrus','https://example.com/ref/herbal-citrus',
       'Kitchen Cleaner','2.00',1500.00,'Rejected: brief changed and budget reduced.',{RequestStatus.Rejected},
       '2026-02-26T23:00:00','2026-02-27T10:10:00'),

      (1016,'dddddddd-dddd-dddd-dddd-dddddddd1016',{userSales},'Al Maya',
       'Grapefruit Musk','https://example.com/ref/grapefruit-musk',
       'Body Mist','3.00',500.00,'Submitted recently for queue testing.',{RequestStatus.Submitted},
       '2026-02-28T08:00:00','2026-02-28T08:05:00');

    SET IDENTITY_INSERT [Request] OFF;
END
");
        }

        private void SeedFormulas(int userPerfumer)
        {
            // Formulas (stable IDs 5001+) + meaningful name + status aligns with request.
            Execute.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [Formula] WHERE [FormulaId] = 'eeeeeeee-eeee-eeee-eeee-eeeeeeee5001')
BEGIN
    SET IDENTITY_INSERT [Formula] ON;

    -- Request 1006 (PendingIngredients): v1..v3
    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[FormulaName],[CreatedByUserId],[Status],[CreatedOn],[UpdatedOn])
    VALUES
      (5001,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5001',1006,1,'IKEA Citrus Wood v1',{userPerfumer},{RequestStatus.PendingIngredients},'2026-02-27T09:00:00','2026-02-27T09:00:00'),
      (5002,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5002',1006,2,'IKEA Citrus Wood v2',{userPerfumer},{RequestStatus.PendingIngredients},'2026-02-27T12:00:00','2026-02-27T12:00:00'),
      (5003,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5003',1006,3,'IKEA Citrus Wood v3',{userPerfumer},{RequestStatus.PendingIngredients},'2026-02-27T16:00:00','2026-02-27T16:00:00');

    -- Request 1012 (ReworkRequired): v1..v4
    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[FormulaName],[CreatedByUserId],[Status],[CreatedOn],[UpdatedOn])
    VALUES
      (5010,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5010',1012,1,'MAF Gourmand Fresh v1',{userPerfumer},{RequestStatus.ReworkRequired},'2026-02-26T21:30:00','2026-02-26T21:30:00'),
      (5011,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5011',1012,2,'MAF Gourmand Fresh v2',{userPerfumer},{RequestStatus.ReworkRequired},'2026-02-27T10:30:00','2026-02-27T10:30:00'),
      (5012,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5012',1012,3,'MAF Gourmand Fresh v3',{userPerfumer},{RequestStatus.ReworkRequired},'2026-02-27T17:30:00','2026-02-27T17:30:00'),
      (5013,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5013',1012,4,'MAF Gourmand Fresh v4 (Final)',{userPerfumer},{RequestStatus.ReworkRequired},'2026-02-28T09:30:00','2026-02-28T09:30:00');

    -- Request 1013 (Completed): v1..v2
    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[FormulaName],[CreatedByUserId],[Status],[CreatedOn],[UpdatedOn])
    VALUES
      (5020,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5020',1013,1,'Amazon Cedar Musk v1',{userPerfumer},{RequestStatus.Completed},'2026-02-26T22:00:00','2026-02-26T22:00:00'),
      (5021,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5021',1013,2,'Amazon Cedar Musk v2',{userPerfumer},{RequestStatus.Completed},'2026-02-27T13:00:00','2026-02-27T13:00:00');

    -- Request 1010 (SurveySent): one formula
    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[FormulaName],[CreatedByUserId],[Status],[CreatedOn],[UpdatedOn])
    VALUES
      (5030,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5030',1010,1,'Carrefour Clean Citrus v1',{userPerfumer},{RequestStatus.SurveySent},'2026-02-26T18:30:00','2026-02-26T18:30:00');

    -- Request 1011 (FeedbackReceived): one formula
    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[FormulaName],[CreatedByUserId],[Status],[CreatedOn],[UpdatedOn])
    VALUES
      (5040,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5040',1011,1,'Talabat Fresh Floral v1',{userPerfumer},{RequestStatus.FeedbackReceived},'2026-02-26T19:30:00','2026-02-26T19:30:00');

    -- Request 1007 (ReadyForLab): one formula
    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[FormulaName],[CreatedByUserId],[Status],[CreatedOn],[UpdatedOn])
    VALUES
      (5050,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5050',1007,1,'OSN Fresh Citrus v1',{userPerfumer},{RequestStatus.ReadyForLab},'2026-02-27T09:05:00','2026-02-27T09:05:00');

    -- Request 1008 (LabWorkInProgress): one formula
    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[FormulaName],[CreatedByUserId],[Status],[CreatedOn],[UpdatedOn])
    VALUES
      (5060,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5060',1008,1,'Etisalat Cedar Grapefruit v1',{userPerfumer},{RequestStatus.LabWorkInProgress},'2026-02-27T11:55:00','2026-02-27T11:55:00');

    -- Request 1009 (InternalQC): one formula
    INSERT INTO [Formula] ([Id],[FormulaId],[RequestId],[VersionNo],[FormulaName],[CreatedByUserId],[Status],[CreatedOn],[UpdatedOn])
    VALUES
      (5070,'eeeeeeee-eeee-eeee-eeee-eeeeeeee5070',1009,1,'ADNOC Sandal Rose v1',{userPerfumer},{RequestStatus.InternalQC},'2026-02-27T15:00:00','2026-02-27T15:00:00');

    SET IDENTITY_INSERT [Formula] OFF;
END
");
        }

        private void SeedFormulaLines()
        {
            // Formula lines (stable IDs 6001+)
            Execute.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [FormulaLine] WHERE [Id] = 6001)
BEGIN
    SET IDENTITY_INSERT [FormulaLine] ON;

    -- Formula 5001 (IKEA v1)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6001,'11111111-0000-0000-0000-000000006001',5001,1,15.00,'Top',1),
      (6002,'11111111-0000-0000-0000-000000006002',5001,2,10.00,'Top',2),
      (6003,'11111111-0000-0000-0000-000000006003',5001,5,25.00,'Heart',3),
      (6004,'11111111-0000-0000-0000-000000006004',5001,3,30.00,'Base',4),
      (6005,'11111111-0000-0000-0000-000000006005',5001,4,20.00,'Base',5);

    -- Formula 5002 (IKEA v2)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6010,'11111111-0000-0000-0000-000000006010',5002,1,20.00,'Top',1),
      (6011,'11111111-0000-0000-0000-000000006011',5002,2,12.00,'Top',2),
      (6012,'11111111-0000-0000-0000-000000006012',5002,5,23.00,'Heart',3),
      (6013,'11111111-0000-0000-0000-000000006013',5002,3,28.00,'Base',4),
      (6014,'11111111-0000-0000-0000-000000006014',5002,4,17.00,'Base',5);

    -- Formula 5003 (IKEA v3)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6020,'11111111-0000-0000-0000-000000006020',5003,1,18.00,'Top',1),
      (6021,'11111111-0000-0000-0000-000000006021',5003,2, 8.00,'Top',2),
      (6022,'11111111-0000-0000-0000-000000006022',5003,5,20.00,'Heart',3),
      (6023,'11111111-0000-0000-0000-000000006023',5003,3,32.00,'Base',4),
      (6024,'11111111-0000-0000-0000-000000006024',5003,4,22.00,'Base',5);

    -- Formula 5050 (OSN ReadyForLab)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6300,'55555555-0000-0000-0000-000000006300',5050,1,12.00,'Top',1),
      (6301,'55555555-0000-0000-0000-000000006301',5050,7,10.00,'Top',2),
      (6302,'55555555-0000-0000-0000-000000006302',5050,5,18.00,'Heart',3),
      (6303,'55555555-0000-0000-0000-000000006303',5050,9,30.00,'Base',4),
      (6304,'55555555-0000-0000-0000-000000006304',5050,10,30.00,'Base',5);

    -- Formula 5060 (Etisalat LabWorkInProgress)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6400,'66666666-0000-0000-0000-000000006400',5060,7,18.00,'Top',1),
      (6401,'66666666-0000-0000-0000-000000006401',5060,4,20.00,'Heart',2),
      (6402,'66666666-0000-0000-0000-000000006402',5060,3,32.00,'Base',3),
      (6403,'66666666-0000-0000-0000-000000006403',5060,9,30.00,'Base',4);

    -- Formula 5070 (ADNOC InternalQC)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6500,'77777777-0000-0000-0000-000000006500',5070,1,10.00,'Top',1),
      (6501,'77777777-0000-0000-0000-000000006501',5070,6,25.00,'Heart',2),
      (6502,'77777777-0000-0000-0000-000000006502',5070,3,35.00,'Base',3),
      (6503,'77777777-0000-0000-0000-000000006503',5070,10,30.00,'Base',4);

    -- Formula 5010 (MAF rework v1)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6100,'22222222-0000-0000-0000-000000006100',5010,1,25.00,'Top',1),
      (6101,'22222222-0000-0000-0000-000000006101',5010,5,30.00,'Heart',2),
      (6102,'22222222-0000-0000-0000-000000006102',5010,3,35.00,'Base',3);

    -- Formula 5013 (MAF final v4)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6110,'22222222-0000-0000-0000-000000006110',5013,7,18.00,'Top',1),
      (6111,'22222222-0000-0000-0000-000000006111',5013,6,25.00,'Heart',2),
      (6112,'22222222-0000-0000-0000-000000006112',5013,3,27.00,'Base',3),
      (6113,'22222222-0000-0000-0000-000000006113',5013,9,30.00,'Base',4);

    -- Completed Formula 5021 (Amazon v2)
    INSERT INTO [FormulaLine] ([Id],[FormulaLineId],[FormulaId],[IngredientCodeMapId],[QtyFor100ml],[NoteType],[LineOrder])
    VALUES
      (6200,'33333333-0000-0000-0000-000000006200',5021,1,15.00,'Top',1),
      (6201,'33333333-0000-0000-0000-000000006201',5021,6,20.00,'Heart',2),
      (6202,'33333333-0000-0000-0000-000000006202',5021,3,35.00,'Base',3),
      (6203,'33333333-0000-0000-0000-000000006203',5021,9,30.00,'Base',4);

    SET IDENTITY_INSERT [FormulaLine] OFF;
END
");
        }

        private void SeedWorkOrders(int userLab, int userManager)
        {
            // Work orders (stable IDs 7001..7004)
            Execute.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [WorkOrder] WHERE [WorkOrderId] = 'abababab-0000-0000-0000-000000007001')
BEGIN
    SET IDENTITY_INSERT [WorkOrder] ON;

    INSERT INTO [WorkOrder]
    (
        [Id],
        [WorkOrderId],
        [RequestId],
        [FormulaId],
        [RequestedVolumeMl],
        [AssignedToUserId],
        [Status],
        [CreatedOn]
    )
    VALUES
      -- ReadyForLab (assigned but not started)
      (7001,'abababab-0000-0000-0000-000000007001',1007,5050,1500.00,{userLab},{WorkOrderStatus.Assigned},'2026-02-27T10:00:00'),

      -- LabWorkInProgress (in progress)
      (7002,'abababab-0000-0000-0000-000000007002',1008,5060, 400.00,{userLab},{WorkOrderStatus.InProgress},'2026-02-27T12:05:00'),

      -- InternalQC (completed lab, awaiting QC / packaging)
      (7003,'abababab-0000-0000-0000-000000007003',1009,5070, 300.00,{userLab},{WorkOrderStatus.Completed},'2026-02-27T15:20:00'),

      -- Completed request (historical work order)
      (7004,'abababab-0000-0000-0000-000000007004',1013,5021,1000.00,{userLab},{WorkOrderStatus.Completed},'2026-02-27T13:40:00');

    SET IDENTITY_INSERT [WorkOrder] OFF;
END
");
        }

        private void SeedWorkOrderLines(int userLab)
        {
            // Work order lines (stable IDs 71001+)
            // Demonstrates: measured lines, replacement, wasted line (status text)
            Execute.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [WorkOrderLine] WHERE [WorkOrderLineId] = 'cdcdcdcd-0000-0000-0000-000000071001')
BEGIN
    SET IDENTITY_INSERT [WorkOrderLine] ON;

    -- WorkOrder 7002 (Etisalat In Progress): partial pours
    INSERT INTO [WorkOrderLine]
    (
        [Id],
        [WorkOrderLineId],
        [WorkOrderId],
        [FormulaLineId],
        [IngredientCodeMapId],
        [QtyMlScaled],
        [StockIdUsed],
        [PouredByUserId],
        [PouredOn],
        [WorkOrderStatus]
    )
    VALUES
      (71001,'cdcdcdcd-0000-0000-0000-000000071001',7002,6400,7, 72.00,'9', {userLab},'2026-02-27T12:20:00','Measured'),
      (71002,'cdcdcdcd-0000-0000-0000-000000071002',7002,6401,4, 80.00,'3', {userLab},'2026-02-27T12:28:00','Measured'),
      (71003,'cdcdcdcd-0000-0000-0000-000000071003',7002,6402,3,128.00,'2', {userLab},'2026-02-27T12:40:00','Measured'),
      (71004,'cdcdcdcd-0000-0000-0000-000000071004',7002,6403,9,120.00,'11',{userLab},'2026-02-27T12:55:00','Measured');

    -- WorkOrder 7003 (ADNOC Completed): replacement + waste example
    INSERT INTO [WorkOrderLine]
    (
        [Id],
        [WorkOrderLineId],
        [WorkOrderId],
        [FormulaLineId],
        [IngredientCodeMapId],
        [QtyMlScaled],
        [StockIdUsed],
        [PouredByUserId],
        [PouredOn],
        [WorkOrderStatus]
    )
    VALUES
      (71100,'cdcdcdcd-0000-0000-0000-000000071100',7003,6500,1, 30.00,'1', {userLab},'2026-02-27T15:30:00','Measured'),
      (71101,'cdcdcdcd-0000-0000-0000-000000071101',7003,6501,6, 75.00,'4', {userLab},'2026-02-27T15:40:00','Measured'),
      (71102,'cdcdcdcd-0000-0000-0000-000000071102',7003,6502,3,105.00,'2', {userLab},'2026-02-27T15:52:00','Measured'),
      -- replaced ingredient for the last base note (amber instead of musk, as example)
      (71103,'cdcdcdcd-0000-0000-0000-000000071103',7003,6503,10,90.00,'12',{userLab},'2026-02-27T16:00:00','Replaced'),
      -- wasted batch line (tracking)
      (71104,'cdcdcdcd-0000-0000-0000-000000071104',7003,NULL, 2,  5.00,'5', {userLab},'2026-02-27T16:02:00','Wasted');

    SET IDENTITY_INSERT [WorkOrderLine] OFF;
END
");
        }

        private void SeedSurveyAndFeedback(int userSales)
        {
            // Surveys + Feedback (stable IDs 9001+ / 9501+)
            Execute.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [Survey] WHERE [SurveyUrlToken] IN ('SVY-CARREFOUR-1010','SVY-TALABAT-1011','SVY-MAF-1012'))
BEGIN
    SET IDENTITY_INSERT [Survey] ON;

    INSERT INTO [Survey]
    (
        [Id],
        [SurveyId],
        [RequestId],
        [FormulaId],
        [SurveyUrlToken],
        [NotesToDisclose],
        [Status],
        [SentOn],
        [CreatedByUserId],
        [CreatedOn]
    )
    VALUES
      -- 1010: Survey Sent (no feedback yet)
      (9001,'ffffffff-ffff-ffff-ffff-ffffffff9001',1010,5030,'SVY-CARREFOUR-1010',
       'Please review scent longevity and projection over 6 hours.',
       2, DATEADD(hour,-6,GETUTCDATE()), {userSales}, DATEADD(hour,-8,GETUTCDATE())),

      -- 1011: Feedback Received
      (9002,'ffffffff-ffff-ffff-ffff-ffffffff9002',1011,5040,'SVY-TALABAT-1011',
       'Focus on top notes balance and overall freshness.',
       3, DATEADD(day,-1,GETUTCDATE()), {userSales}, DATEADD(day,-1,GETUTCDATE())),

      -- 1012: Rework Required
      (9003,'ffffffff-ffff-ffff-ffff-ffffffff9003',1012,5010,'SVY-MAF-1012',
       'Client is sensitive to sweetness; reduce vanilla feel.',
       3, DATEADD(day,-2,GETUTCDATE()), {userSales}, DATEADD(day,-2,GETUTCDATE()));

    SET IDENTITY_INSERT [Survey] OFF;
END
");

            Execute.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Feedback] WHERE [FeedbackId] IN ('abababab-abab-abab-abab-abababab9501','abababab-abab-abab-abab-abababab9502','abababab-abab-abab-abab-abababab9503'))
BEGIN
    SET IDENTITY_INSERT [Feedback] ON;

    -- 1011: good feedback (minor tweak)
    INSERT INTO [Feedback]
    (
        [Id],
        [FeedbackId],
        [SurveyId],
        [RequestId],
        [SubmittedBy],
        [FeedbackType],
        [FeedbackText],
        [AudioUrl],
        [Rating],
        [SubmittedOn]
    )
    VALUES
    (
        9501,
        'abababab-abab-abab-abab-abababab9501',
        9002,
        1011,
        'Client Contact - Talabat',
        'Text',
        'Nice freshness. Good performance. Minor tweak: slightly reduce sharp citrus at opening.',
        NULL,
        4,
        '2026-02-27T14:30:00'
    );

    -- 1012: poor feedback -> rework required
    INSERT INTO [Feedback]
    (
        [Id],
        [FeedbackId],
        [SurveyId],
        [RequestId],
        [SubmittedBy],
        [FeedbackType],
        [FeedbackText],
        [AudioUrl],
        [Rating],
        [SubmittedOn]
    )
    VALUES
    (
        9502,
        'abababab-abab-abab-abab-abababab9502',
        9003,
        1012,
        'Client Contact - MAF',
        'Text',
        'Too sweet and heavy. Needs more freshness and less vanilla feel. Please rework and send v2.',
        NULL,
        1,
        '2026-02-27T15:00:00'
    );

    -- 1013: completed request (quick post-delivery note)
    INSERT INTO [Feedback]
    (
        [Id],
        [FeedbackId],
        [SurveyId],
        [RequestId],
        [SubmittedBy],
        [FeedbackType],
        [FeedbackText],
        [AudioUrl],
        [Rating],
        [SubmittedOn]
    )
    VALUES
    (
        9503,
        'abababab-abab-abab-abab-abababab9503',
        NULL,
        1013,
        'Internal Note (Sales)',
        'Text',
        'Customer approved v2. Proceeded to packaging and delivery.',
        NULL,
        5,
        '2026-02-27T13:35:00'
    );

    SET IDENTITY_INSERT [Feedback] OFF;
END
");
        }




        //====================================================================
        private void SeedNotifications(
            int userSales,
            int userManager,
            int userPerfumer,
            int userInventory,
            int userLab,
            int userQc)
        {
            // Define status ID constants
            const int STATUS_QUEUED = 1;
            const int STATUS_SENT = 2;
            const int STATUS_FAILED = 3;
            const int STATUS_READ = 4;

            Execute.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [Notification] WHERE [Id] IN (8001,8002,8003,8004,8005,8006,8007,8008,8009,8010,8011,8012,8013,8014,8015,8016,8017,8018,8019,8020))
BEGIN
    SET IDENTITY_INSERT [Notification] ON;

    INSERT INTO [Notification]
    (
        [Id],
        [NotificationId],
        [EventType],
        [RequestId],
        [ToUserId],
        [Channel],
        [Message],
        [Status],  -- This is now StatusId (int)
        [SentOn],
        [CreatedOn]
    )
    VALUES
      -- Submitted -> manager (queued)
      (8001,'99999999-0000-0000-0000-000000008001','RequestSubmitted',1002,{userManager},'InApp',
       'New request submitted. Please assign perfumer.',{STATUS_QUEUED},NULL,DATEADD(minute,-30,GETUTCDATE())),

      -- AwaitingFormula -> perfumer (sent)
      (8002,'99999999-0000-0000-0000-000000008002','AwaitingFormula',1004,{userPerfumer},'InApp',
       'Request awaiting formula. Please start formulation.',{STATUS_SENT},DATEADD(hour,-6,GETUTCDATE()),DATEADD(hour,-6,GETUTCDATE())),

      -- PendingIngredients -> inventory (sent)
      (8003,'99999999-0000-0000-0000-000000008003','StockLow',1006,{userInventory},'InApp',
       'Stock low / missing ingredients (IC-002 / IC-019). Please replenish.',{STATUS_SENT},DATEADD(hour,-12,GETUTCDATE()),DATEADD(hour,-12,GETUTCDATE())),

      -- PendingIngredients -> sales (sent)
      (8004,'99999999-0000-0000-0000-000000008004','RequestBlocked',1006,{userSales},'InApp',
       'Request blocked: pending ingredients (stock low).',{STATUS_SENT},DATEADD(hour,-12,GETUTCDATE()),DATEADD(hour,-12,GETUTCDATE())),

      -- ReadyForLab -> lab tech (sent)
      (8005,'99999999-0000-0000-0000-000000008005','ReadyForLab',1007,{userLab},'InApp',
       'Ready for lab. Please execute work order WO-7001.',{STATUS_SENT},DATEADD(hour,-18,GETUTCDATE()),DATEADD(hour,-18,GETUTCDATE())),

      -- LabWorkInProgress -> manager (sent)
      (8006,'99999999-0000-0000-0000-000000008006','LabStarted',1008,{userManager},'InApp',
       'Lab work started by technician (WO-7002).',{STATUS_SENT},DATEADD(hour,-16,GETUTCDATE()),DATEADD(hour,-16,GETUTCDATE())),

      -- InternalQC -> QC (queued)
      (8007,'99999999-0000-0000-0000-000000008007','InternalQC',1009,{userQc},'InApp',
       'Internal QC required before sending to client.',{STATUS_QUEUED},NULL,DATEADD(hour,-10,GETUTCDATE())),

      -- SurveySent -> sales (sent)
      (8008,'99999999-0000-0000-0000-000000008008','SurveySent',1010,{userSales},'InApp',
       'Survey sent to client. Awaiting feedback.',{STATUS_SENT},DATEADD(day,-1,GETUTCDATE()),DATEADD(day,-1,GETUTCDATE())),

      -- FeedbackReceived -> sales (sent)
      (8009,'99999999-0000-0000-0000-000000008009','FeedbackReceived',1011,{userSales},'InApp',
       'Feedback received from client.',{STATUS_SENT},DATEADD(hour,-20,GETUTCDATE()),DATEADD(hour,-20,GETUTCDATE())),

      -- ReworkRequired -> perfumer (sent)
      (8010,'99999999-0000-0000-0000-000000008010','ReworkRequired',1012,{userPerfumer},'InApp',
       'Client feedback poor. Rework required (new formula version).',{STATUS_SENT},DATEADD(hour,-19,GETUTCDATE()),DATEADD(hour,-19,GETUTCDATE())),

      -- Stock expiry alert -> inventory
      (8011,'99999999-0000-0000-0000-000000008011','StockExpiry',1006,{userInventory},'InApp',
       'Expiry alert: IC-001 batch B-1004 expiring within 7 days.',{STATUS_SENT},DATEADD(hour,-5,GETUTCDATE()),DATEADD(hour,-5,GETUTCDATE())),

      -- Work order assigned -> lab
      (8012,'99999999-0000-0000-0000-000000008012','WorkOrderAssigned',1007,{userLab},'InApp',
       'Work order assigned to you: WO-7001 (OSN Fresh Citrus).',{STATUS_SENT},DATEADD(hour,-18,GETUTCDATE()),DATEADD(hour,-18,GETUTCDATE())),

      -- Work order in progress -> sales (visibility)
      (8013,'99999999-0000-0000-0000-000000008013','WorkOrderInProgress',1008,{userSales},'InApp',
       'Lab started mixing for Etisalat request (WO-7002).',{STATUS_SENT},DATEADD(hour,-16,GETUTCDATE()),DATEADD(hour,-16,GETUTCDATE())),

      -- QC complete -> manager (example queued)
      (8014,'99999999-0000-0000-0000-000000008014','QCCompleted',1009,{userManager},'InApp',
       'QC completed for ADNOC request. Ready to send to client.',{STATUS_QUEUED},NULL,DATEADD(hour,-1,GETUTCDATE())),

      -- Cancelled / Rejected visibility
      (8015,'99999999-0000-0000-0000-000000008015','RequestCancelled',1014,{userManager},'InApp',
       'Careem request cancelled by customer.',{STATUS_SENT},DATEADD(day,-1,GETUTCDATE()),DATEADD(day,-1,GETUTCDATE())),
      (8016,'99999999-0000-0000-0000-000000008016','RequestRejected',1015,{userManager},'InApp',
       'Noon Food request rejected due to brief/budget change.',{STATUS_SENT},DATEADD(day,-1,GETUTCDATE()),DATEADD(day,-1,GETUTCDATE())),

      -- Perfumer assignment (example)
      (8017,'99999999-0000-0000-0000-000000008017','PerfumerAssigned',1002,{userPerfumer},'InApp',
       'You have been assigned to GulfCo request. Please start formulation.',{STATUS_QUEUED},NULL,DATEADD(minute,-25,GETUTCDATE())),

      -- Inventory replenished (example)
      (8018,'99999999-0000-0000-0000-000000008018','StockReplenished',1006,{userSales},'InApp',
       'Inventory updated stock for blocked request (IC-002 / IC-019). Please resume workflow.',{STATUS_QUEUED},NULL,DATEADD(minute,-10,GETUTCDATE())),

      -- New submitted request (1016) -> manager
      (8019,'99999999-0000-0000-0000-000000008019','RequestSubmitted',1016,{userManager},'InApp',
       'New request submitted (Al Maya). Please assign perfumer.',{STATUS_QUEUED},NULL,DATEADD(minute,-5,GETUTCDATE())),

      -- Completed -> sales
      (8020,'99999999-0000-0000-0000-000000008020','RequestCompleted',1013,{userSales},'InApp',
       'Request completed (Amazon). Archive and close out.',{STATUS_SENT},DATEADD(day,-1,GETUTCDATE()),DATEADD(day,-1,GETUTCDATE()));

    SET IDENTITY_INSERT [Notification] OFF;
END
");
        }
        public override void Down()
        {
            // Intentionally left blank (seed-only).
            // If you need a cleanup, implement deletes in reverse FK order using the known IDs/GUIDs.
        }
    }
}