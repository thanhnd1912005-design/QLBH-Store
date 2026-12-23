IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE TABLE [Products] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(200) COLLATE Vietnamese_100_CI_AI NOT NULL,
        [Category] nvarchar(100) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [Color] nvarchar(50) NOT NULL,
        [Size] nvarchar(20) NOT NULL,
        [Stock] int NOT NULL,
        [ImageUrl] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Inventory] CHECK (Price>=0 AND Stock>=0),
        CONSTRAINT [CK_Product] CHECK (LEN(LTRIM(Name))>0 AND LEN(LTRIM(Category))>0 AND LEN(LTRIM(Color))>0 AND Size IN ('S','M','L','XL','XXL'))
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(255) COLLATE Latin1_General_100_CI_AS NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [Phone] nvarchar(20) NULL,
        [Role] nvarchar(10) NOT NULL DEFAULT N'Customer',
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_Users_Email] UNIQUE ([Email]),
        CONSTRAINT [CK_User] CHECK (LEN(LTRIM(FullName))>0 AND LEN(PasswordHash)>0 AND LEN(Email)>0 AND Role IN ('Admin','Customer'))
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE TABLE [PasswordResetTokens] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] int NOT NULL,
        [TokenHash] nvarchar(64) NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [UsedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_PasswordResetTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Reset] CHECK (ExpiresAt>CreatedAt AND LEN(TokenHash)=64),
        CONSTRAINT [FK_PasswordResetTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE TABLE [UserSessions] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] int NOT NULL,
        [RefreshTokenHash] nvarchar(64) NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [RevokedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_UserSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Session] CHECK (ExpiresAt>CreatedAt AND LEN(RefreshTokenHash)=64),
        CONSTRAINT [FK_UserSessions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PasswordResetTokens_TokenHash] ON [PasswordResetTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE INDEX [IX_PasswordResetTokens_UserId] ON [PasswordResetTokens] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE INDEX [IX_Products_Category_Color_Size] ON [Products] ([Category], [Color], [Size]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE INDEX [IX_Products_Name] ON [Products] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE INDEX [IX_Products_Price] ON [Products] ([Price]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserSessions_RefreshTokenHash] ON [UserSessions] ([RefreshTokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    CREATE INDEX [IX_UserSessions_UserId] ON [UserSessions] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221163220_Initial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261221163220_Initial', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222082225_StockHistory'
)
BEGIN
    CREATE TABLE [StockMovements] (
        [Id] int NOT NULL IDENTITY,
        [ProductId] int NULL,
        [Label] nvarchar(300) NOT NULL,
        [Before] int NOT NULL,
        [After] int NOT NULL,
        [Reason] nvarchar(200) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_StockMovements] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_StockMovement] CHECK ([Before] >= 0 AND [After] >= 0 AND [Before] <> [After] AND LEN(Reason)>0),
        CONSTRAINT [FK_StockMovements_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222082225_StockHistory'
)
BEGIN
    CREATE INDEX [IX_StockMovements_ProductId_Id] ON [StockMovements] ([ProductId], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222082225_StockHistory'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261222082225_StockHistory', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223083427_Shopping'
)
BEGIN
    CREATE TABLE [CartItems] (
        [UserId] int NOT NULL,
        [ProductId] int NOT NULL,
        [Quantity] int NOT NULL,
        [Version] rowversion NOT NULL,
        CONSTRAINT [PK_CartItems] PRIMARY KEY ([UserId], [ProductId]),
        CONSTRAINT [CK_CartQuantity] CHECK (Quantity > 0),
        CONSTRAINT [FK_CartItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CartItems_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223083427_Shopping'
)
BEGIN
    CREATE INDEX [IX_CartItems_ProductId] ON [CartItems] ([ProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223083427_Shopping'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223083427_Shopping', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223083935_Coupons'
)
BEGIN
    CREATE TABLE [Coupons] (
        [Code] nvarchar(20) NOT NULL,
        [Percent] int NOT NULL,
        [MaxDiscount] bigint NOT NULL,
        [Active] bit NOT NULL,
        [ExpiresUtc] datetime2 NULL,
        CONSTRAINT [PK_Coupons] PRIMARY KEY ([Code]),
        CONSTRAINT [CK_Coupon] CHECK ([Percent] BETWEEN 1 AND 100 AND MaxDiscount > 0)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223083935_Coupons'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Code', N'Active', N'ExpiresUtc', N'MaxDiscount', N'Percent') AND [object_id] = OBJECT_ID(N'[Coupons]'))
        SET IDENTITY_INSERT [Coupons] ON;
    EXEC(N'INSERT INTO [Coupons] ([Code], [Active], [ExpiresUtc], [MaxDiscount], [Percent])
    VALUES (N''SHOP15'', CAST(1 AS bit), NULL, CAST(100000 AS bigint), 15)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Code', N'Active', N'ExpiresUtc', N'MaxDiscount', N'Percent') AND [object_id] = OBJECT_ID(N'[Coupons]'))
        SET IDENTITY_INSERT [Coupons] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223083935_Coupons'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223083935_Coupons', N'10.0.16');
END;

COMMIT;
GO
BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223094035_PurchaseHistory'
)
BEGIN
    CREATE TABLE [Purchases] (
        [Id] bigint NOT NULL IDENTITY,
        [CustomerId] int NULL,
        [PurchasedAt] datetimeoffset NOT NULL,
        [Total] decimal(29,2) NOT NULL,
        [Discount] decimal(29,2) NOT NULL,
        [Code] nvarchar(20) NULL,
        CONSTRAINT [PK_Purchases] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PurchaseTotal] CHECK (Total > 0 AND Discount BETWEEN 0 AND Total),
        CONSTRAINT [FK_Purchases_Users_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223094035_PurchaseHistory'
)
BEGIN
    CREATE TABLE [PurchaseLines] (
        [PurchaseId] bigint NOT NULL,
        [ProductId] int NOT NULL,
        [Label] nvarchar(300) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [Quantity] int NOT NULL,
        CONSTRAINT [PK_PurchaseLines] PRIMARY KEY ([PurchaseId], [ProductId]),
        CONSTRAINT [CK_PurchaseLine] CHECK (Price > 0 AND Quantity > 0),
        CONSTRAINT [FK_PurchaseLines_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223094035_PurchaseHistory'
)
BEGIN
    CREATE INDEX [IX_Purchases_CustomerId_Id] ON [Purchases] ([CustomerId], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223094035_PurchaseHistory'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223094035_PurchaseHistory', N'10.0.16');
END;

COMMIT;
GO
