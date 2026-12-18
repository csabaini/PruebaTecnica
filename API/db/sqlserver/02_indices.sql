USE MesaAyuda;
GO

CREATE NONCLUSTERED INDEX IX_Tickets_Status_Priority_CreatedAt
    ON dbo.Tickets (Status, Priority, CreatedAt DESC)
    INCLUDE (Title, CreatedById);
GO

CREATE NONCLUSTERED INDEX IX_Comments_TicketId_CreatedAt
    ON dbo.Comments (TicketId, CreatedAt);
GO

CREATE NONCLUSTERED INDEX IX_Tickets_CreatedById_CreatedAt
    ON dbo.Tickets (CreatedById, CreatedAt);
GO

CREATE NONCLUSTERED INDEX IX_Comments_CreatedById
    ON dbo.Comments (CreatedById);
GO
