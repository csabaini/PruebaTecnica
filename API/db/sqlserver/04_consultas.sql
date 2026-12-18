USE MesaAyuda;
GO

DECLARE @Status   TINYINT = 1;
DECLARE @Priority TINYINT = NULL;
DECLARE @Page     INT     = 1;
DECLARE @PageSize INT     = 10;

SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.Status,
    t.CreatedAt,
    u.DisplayName           AS CreatedByName,
    COUNT(c.Id)             AS CommentsCount,
    COUNT(*) OVER ()        AS TotalCount
FROM dbo.Tickets AS t
INNER JOIN dbo.Users AS u
    ON u.Id = t.CreatedById
LEFT JOIN dbo.Comments AS c
    ON c.TicketId = t.Id
WHERE (@Status IS NULL OR t.Status = @Status)
  AND (@Priority IS NULL OR t.Priority = @Priority)
GROUP BY t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName
ORDER BY t.CreatedAt DESC, t.Id
OFFSET (@Page - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY
OPTION (RECOMPILE);
GO

DECLARE @Desde DATETIME2(3) = DATEADD(MONTH, -1, SYSUTCDATETIME());

SELECT TOP (5)
    u.Id,
    u.DisplayName,
    u.Email,
    COUNT(t.Id) AS TicketsCreados
FROM dbo.Users AS u
INNER JOIN dbo.Tickets AS t
    ON t.CreatedById = u.Id
WHERE t.CreatedAt >= @Desde
GROUP BY u.Id, u.DisplayName, u.Email
ORDER BY TicketsCreados DESC, u.DisplayName;
GO

DECLARE @q        NVARCHAR(100) = N'vpn';
DECLARE @Page     INT = 1;
DECLARE @PageSize INT = 10;
DECLARE @Patron   NVARCHAR(204) =
    N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@q, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') + N'%';

SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.Status,
    t.CreatedAt,
    u.DisplayName AS CreatedByName
FROM dbo.Tickets AS t
INNER JOIN dbo.Users AS u
    ON u.Id = t.CreatedById
WHERE t.Title       LIKE @Patron ESCAPE N'\'
   OR t.Description LIKE @Patron ESCAPE N'\'
ORDER BY t.CreatedAt DESC, t.Id
OFFSET (@Page - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY;
GO

DECLARE @Dias   INT = 7;
DECLARE @Limite DATETIME2(3) = DATEADD(DAY, -@Dias, SYSUTCDATETIME());

SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.Status,
    t.CreatedAt,
    DATEDIFF(DAY, t.CreatedAt, SYSUTCDATETIME()) AS DiasAbierto,
    u.DisplayName                                AS CreatedByName,
    COUNT(c.Id)                                  AS CommentsCount
FROM dbo.Tickets AS t
INNER JOIN dbo.Users AS u
    ON u.Id = t.CreatedById
LEFT JOIN dbo.Comments AS c
    ON c.TicketId = t.Id
WHERE t.CreatedAt < @Limite
  AND t.Status <> 4
GROUP BY t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName
ORDER BY t.CreatedAt, t.Id;
GO
