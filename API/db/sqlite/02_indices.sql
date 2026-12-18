CREATE INDEX IF NOT EXISTS IX_Tickets_Status_Priority_CreatedAt ON Tickets (Status, Priority, CreatedAt);

CREATE INDEX IF NOT EXISTS IX_Comments_TicketId_CreatedAt ON Comments (TicketId, CreatedAt);

CREATE INDEX IF NOT EXISTS IX_Tickets_CreatedById ON Tickets (CreatedById);

CREATE INDEX IF NOT EXISTS IX_Comments_CreatedById ON Comments (CreatedById);

CREATE INDEX IF NOT EXISTS IX_Tickets_CreatedAt ON Tickets (CreatedAt);
