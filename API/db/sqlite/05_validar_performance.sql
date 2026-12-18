ANALYZE;

EXPLAIN QUERY PLAN
SELECT t.Id, t.Title, t.Priority, t.Status, t.CreatedAt
FROM Tickets AS t
WHERE t.Status = 1
  AND t.Priority = 3
ORDER BY t.CreatedAt DESC
LIMIT 10 OFFSET 0;

EXPLAIN QUERY PLAN
SELECT t.Id, COUNT(c.Id)
FROM Tickets AS t
LEFT JOIN Comments AS c
    ON c.TicketId = t.Id
GROUP BY t.Id;
