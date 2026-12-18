SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.Status,
    t.CreatedAt,
    u.DisplayName      AS CreatedByName,
    COUNT(c.Id)        AS CommentsCount,
    COUNT(*) OVER ()   AS TotalCount
FROM Tickets AS t
INNER JOIN Users AS u
    ON u.Id = t.CreatedById
LEFT JOIN Comments AS c
    ON c.TicketId = t.Id
WHERE t.Status = 1
  AND t.Priority IN (1, 2, 3, 4)
GROUP BY t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName
ORDER BY t.CreatedAt DESC, t.Id
LIMIT 10 OFFSET 0;

SELECT
    u.Id,
    u.DisplayName,
    u.Email,
    COUNT(t.Id) AS TicketsCreados
FROM Users AS u
INNER JOIN Tickets AS t
    ON t.CreatedById = u.Id
WHERE t.CreatedAt >= datetime('now', '-1 month')
GROUP BY u.Id, u.DisplayName, u.Email
ORDER BY TicketsCreados DESC, u.DisplayName
LIMIT 5;

SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.Status,
    t.CreatedAt,
    u.DisplayName AS CreatedByName
FROM Tickets AS t
INNER JOIN Users AS u
    ON u.Id = t.CreatedById
WHERE t.Title LIKE '%' || 'vpn' || '%' ESCAPE '\'
   OR t.Description LIKE '%' || 'vpn' || '%' ESCAPE '\'
ORDER BY t.CreatedAt DESC, t.Id
LIMIT 10 OFFSET 0;

SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.Status,
    t.CreatedAt,
    CAST(julianday('now') - julianday(t.CreatedAt) AS INTEGER) AS DiasAbierto,
    u.DisplayName                                              AS CreatedByName,
    COUNT(c.Id)                                                AS CommentsCount
FROM Tickets AS t
INNER JOIN Users AS u
    ON u.Id = t.CreatedById
LEFT JOIN Comments AS c
    ON c.TicketId = t.Id
WHERE t.CreatedAt < datetime('now', '-7 days')
  AND t.Status <> 4
GROUP BY t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName
ORDER BY t.CreatedAt, t.Id;
