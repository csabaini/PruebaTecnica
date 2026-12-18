PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS Comments;
DROP TABLE IF EXISTS Tickets;
DROP TABLE IF EXISTS Users;

CREATE TABLE Users
(
    Id          TEXT NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Email       TEXT NOT NULL CHECK (length(Email) <= 150 AND Email LIKE '_%@_%._%'),
    DisplayName TEXT NOT NULL CHECK (length(DisplayName) BETWEEN 2 AND 100),
    CreatedAt   TEXT NOT NULL
);

CREATE TABLE Tickets
(
    Id          TEXT    NOT NULL CONSTRAINT PK_Tickets PRIMARY KEY,
    Title       TEXT    NOT NULL CHECK (length(Title) BETWEEN 5 AND 120),
    Description TEXT    NOT NULL CHECK (length(Description) BETWEEN 10 AND 2000),
    Priority    INTEGER NOT NULL CHECK (Priority BETWEEN 1 AND 4),
    Status      INTEGER NOT NULL DEFAULT 1 CHECK (Status BETWEEN 1 AND 4),
    CreatedAt   TEXT    NOT NULL,
    UpdatedAt   TEXT    NOT NULL,
    CreatedById TEXT    NOT NULL,
    CONSTRAINT FK_Tickets_Users_CreatedById FOREIGN KEY (CreatedById) REFERENCES Users (Id) ON DELETE RESTRICT
);

CREATE TABLE Comments
(
    Id          TEXT NOT NULL CONSTRAINT PK_Comments PRIMARY KEY,
    TicketId    TEXT NOT NULL,
    Text        TEXT NOT NULL CHECK (length(Text) BETWEEN 2 AND 1000),
    CreatedAt   TEXT NOT NULL,
    CreatedById TEXT NOT NULL,
    CONSTRAINT FK_Comments_Tickets_TicketId FOREIGN KEY (TicketId) REFERENCES Tickets (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Comments_Users_CreatedById FOREIGN KEY (CreatedById) REFERENCES Users (Id) ON DELETE RESTRICT
);

CREATE UNIQUE INDEX IX_Users_Email ON Users (Email);
