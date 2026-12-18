USE MesaAyuda;
GO

SET NOCOUNT ON;

DECLARE @Ana   UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111111';
DECLARE @Luis  UNIQUEIDENTIFIER = '22222222-2222-2222-2222-222222222222';
DECLARE @Maria UNIQUEIDENTIFIER = '33333333-3333-3333-3333-333333333333';
DECLARE @Ahora DATETIME2(3) = SYSUTCDATETIME();

INSERT INTO dbo.Users (Id, Email, DisplayName, CreatedAt) VALUES
    (@Ana,   N'ana.perez@tecnova.com',   N'Ana Pérez',   DATEADD(DAY, -90, @Ahora)),
    (@Luis,  N'luis.gomez@tecnova.com',  N'Luis Gómez',  DATEADD(DAY, -90, @Ahora)),
    (@Maria, N'maria.lopez@tecnova.com', N'María López', DATEADD(DAY, -90, @Ahora));

INSERT INTO dbo.Tickets (Id, Title, Description, Priority, Status, CreatedAt, UpdatedAt, CreatedById) VALUES
    ('A0000000-0000-0000-0000-000000000001', N'La conexión VPN se cae cada hora',      N'La VPN corporativa se desconecta cada sesenta minutos.',          3, 1, DATEADD(HOUR, -5, @Ahora),  DATEADD(HOUR, -5, @Ahora),  @Ana),
    ('A0000000-0000-0000-0000-000000000002', N'Impresora del piso 3 atascada',         N'La impresora muestra un error de atasco después de cada trabajo.', 1, 1, DATEADD(DAY, -12, @Ahora),  DATEADD(DAY, -12, @Ahora),  @Luis),
    ('A0000000-0000-0000-0000-000000000003', N'El módulo de facturas del ERP falla',   N'Los usuarios reciben un error HTTP 500 al abrir facturas.',       4, 2, DATEADD(DAY, -2, @Ahora),   DATEADD(DAY, -1, @Ahora),   @Maria),
    ('A0000000-0000-0000-0000-000000000004', N'Restablecer contraseña de nuevo ingreso', N'Una persona nueva necesita restablecer su contraseña inicial.',  2, 3, DATEADD(DAY, -3, @Ahora),   DATEADD(DAY, -2, @Ahora),   @Ana),
    ('A0000000-0000-0000-0000-000000000005', N'Solicitud de licencia de Visio',        N'El área de procesos necesita una licencia de Visio.',             1, 4, DATEADD(DAY, -45, @Ahora),  DATEADD(DAY, -40, @Ahora),  @Ana),
    ('A0000000-0000-0000-0000-000000000006', N'Outlook no sincroniza el calendario',   N'Las reuniones creadas desde el celular no aparecen en Outlook.',  2, 2, DATEADD(DAY, -9, @Ahora),   DATEADD(DAY, -8, @Ahora),   @Maria),
    ('A0000000-0000-0000-0000-000000000007', N'Correo con archivo sospechoso',         N'Varias personas recibieron un adjunto de un remitente desconocido.', 4, 1, DATEADD(DAY, -1, @Ahora), DATEADD(DAY, -1, @Ahora),   @Luis),
    ('A0000000-0000-0000-0000-000000000008', N'Actualizar antivirus en ventas',        N'La base de firmas del antivirus está desactualizada.',            3, 1, DATEADD(DAY, -8, @Ahora),   DATEADD(DAY, -8, @Ahora),   @Ana);

INSERT INTO dbo.Comments (TicketId, Text, CreatedAt, CreatedById) VALUES
    ('A0000000-0000-0000-0000-000000000003', N'Infraestructura revisa los logs del servidor.',       DATEADD(HOUR, -30, @Ahora), @Luis),
    ('A0000000-0000-0000-0000-000000000003', N'Se encontró un error de conexión a la base de datos.', DATEADD(HOUR, -20, @Ahora), @Maria),
    ('A0000000-0000-0000-0000-000000000001', N'Se pidió el log del cliente VPN.',                     DATEADD(HOUR, -4, @Ahora),  @Luis),
    ('A0000000-0000-0000-0000-000000000006', N'Se reinstaló el perfil de Outlook.',                   DATEADD(DAY, -8, @Ahora),   @Ana);
GO
