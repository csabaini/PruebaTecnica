USE MesaAyuda;
GO

SET STATISTICS IO ON;
GO

SELECT *
FROM dbo.Tickets
WHERE YEAR(CreatedAt) = YEAR(SYSUTCDATETIME())
  AND MONTH(CreatedAt) = MONTH(SYSUTCDATETIME());
GO

DECLARE @InicioMes DATETIME2(3) = DATEFROMPARTS(YEAR(SYSUTCDATETIME()), MONTH(SYSUTCDATETIME()), 1);

SELECT t.Id, t.Title, t.Status, t.CreatedAt
FROM dbo.Tickets AS t
WHERE t.CreatedAt >= @InicioMes
  AND t.CreatedAt < DATEADD(MONTH, 1, @InicioMes);
GO

SELECT
    t.Id,
    t.Title,
    (SELECT COUNT(*) FROM dbo.Comments AS c WHERE c.TicketId = t.Id)             AS CommentsCount,
    (SELECT u.DisplayName FROM dbo.Users AS u WHERE u.Id = t.CreatedById)       AS CreatedByName
FROM dbo.Tickets AS t;
GO

SELECT
    t.Id,
    t.Title,
    COUNT(c.Id)   AS CommentsCount,
    u.DisplayName AS CreatedByName
FROM dbo.Tickets AS t
INNER JOIN dbo.Users AS u
    ON u.Id = t.CreatedById
LEFT JOIN dbo.Comments AS c
    ON c.TicketId = t.Id
GROUP BY t.Id, t.Title, u.DisplayName;
GO

SET STATISTICS IO OFF;
GO
