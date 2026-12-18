USE MesaAyuda;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

DECLARE @Status TINYINT = 1;
DECLARE @Priority TINYINT = 3;

SELECT t.Id, t.Title, t.Priority, t.Status, t.CreatedAt
FROM dbo.Tickets AS t
WHERE t.Status = @Status
  AND t.Priority = @Priority
ORDER BY t.CreatedAt DESC
OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY;
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

UPDATE STATISTICS dbo.Tickets WITH FULLSCAN;
UPDATE STATISTICS dbo.Comments WITH FULLSCAN;
GO

SELECT
    OBJECT_NAME(s.object_id) AS Tabla,
    i.name                   AS Indice,
    s.user_seeks,
    s.user_scans,
    s.user_lookups,
    s.user_updates
FROM sys.dm_db_index_usage_stats AS s
INNER JOIN sys.indexes AS i
    ON i.object_id = s.object_id AND i.index_id = s.index_id
WHERE s.database_id = DB_ID()
ORDER BY Tabla, Indice;
GO

SELECT
    d.statement           AS Tabla,
    d.equality_columns,
    d.inequality_columns,
    d.included_columns,
    gs.avg_user_impact
FROM sys.dm_db_missing_index_details AS d
INNER JOIN sys.dm_db_missing_index_groups AS g
    ON g.index_handle = d.index_handle
INNER JOIN sys.dm_db_missing_index_group_stats AS gs
    ON gs.group_handle = g.index_group_handle
WHERE d.database_id = DB_ID();
GO
