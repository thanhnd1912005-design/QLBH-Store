SELECT DB_NAME() AS DbName, (SELECT COUNT(*) FROM Users) UsersCount,(SELECT COUNT(*) FROM Products) ProductsCount,(SELECT COUNT(*) FROM UserSessions) SessionsCount,(SELECT COUNT(*) FROM PasswordResetTokens) ResetsCount;
SELECT Role,COUNT(*) AS Accounts FROM Users GROUP BY Role;
SELECT COUNT(*) AS ActiveSessions FROM UserSessions WHERE RevokedAt IS NULL AND ExpiresAt>SYSUTCDATETIME();
SELECT COUNT(*) AS ActiveResets FROM PasswordResetTokens WHERE UsedAt IS NULL AND ExpiresAt>SYSUTCDATETIME();
SELECT type_desc,COUNT(*) AS ConstraintsCount FROM sys.objects WHERE type IN ('PK','F','UQ','C') AND parent_object_id<>OBJECT_ID('__EFMigrationsHistory') GROUP BY type_desc;
SELECT MIN(Price) MinPrice,MAX(Price) MaxPrice,COUNT(CASE WHEN Stock=0 THEN 1 END) SoldOut FROM Products;
