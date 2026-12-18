PRAGMA foreign_keys = ON;

INSERT INTO Users (Id, Email, DisplayName, CreatedAt) VALUES
    ('11111111-1111-1111-1111-111111111111', 'ana.perez@tecnova.com',   'Ana Pérez',   datetime('now', '-90 days')),
    ('22222222-2222-2222-2222-222222222222', 'luis.gomez@tecnova.com',  'Luis Gómez',  datetime('now', '-90 days')),
    ('33333333-3333-3333-3333-333333333333', 'maria.lopez@tecnova.com', 'María López', datetime('now', '-90 days'));

INSERT INTO Tickets (Id, Title, Description, Priority, Status, CreatedAt, UpdatedAt, CreatedById) VALUES
    ('A0000000-0000-0000-0000-000000000001', 'La conexión VPN se cae cada hora',        'La VPN corporativa se desconecta cada sesenta minutos.',             3, 1, datetime('now', '-5 hours'),  datetime('now', '-5 hours'),  '11111111-1111-1111-1111-111111111111'),
    ('A0000000-0000-0000-0000-000000000002', 'Impresora del piso 3 atascada',           'La impresora muestra un error de atasco después de cada trabajo.',   1, 1, datetime('now', '-12 days'),  datetime('now', '-12 days'),  '22222222-2222-2222-2222-222222222222'),
    ('A0000000-0000-0000-0000-000000000003', 'El módulo de facturas del ERP falla',     'Los usuarios reciben un error HTTP 500 al abrir facturas.',          4, 2, datetime('now', '-2 days'),   datetime('now', '-1 days'),   '33333333-3333-3333-3333-333333333333'),
    ('A0000000-0000-0000-0000-000000000004', 'Restablecer contraseña de nuevo ingreso', 'Una persona nueva necesita restablecer su contraseña inicial.',      2, 3, datetime('now', '-3 days'),   datetime('now', '-2 days'),   '11111111-1111-1111-1111-111111111111'),
    ('A0000000-0000-0000-0000-000000000005', 'Solicitud de licencia de Visio',          'El área de procesos necesita una licencia de Visio.',                1, 4, datetime('now', '-45 days'),  datetime('now', '-40 days'),  '11111111-1111-1111-1111-111111111111'),
    ('A0000000-0000-0000-0000-000000000006', 'Outlook no sincroniza el calendario',     'Las reuniones creadas desde el celular no aparecen en Outlook.',     2, 2, datetime('now', '-9 days'),   datetime('now', '-8 days'),   '33333333-3333-3333-3333-333333333333'),
    ('A0000000-0000-0000-0000-000000000007', 'Correo con archivo sospechoso',           'Varias personas recibieron un adjunto de un remitente desconocido.', 4, 1, datetime('now', '-1 days'),   datetime('now', '-1 days'),   '22222222-2222-2222-2222-222222222222'),
    ('A0000000-0000-0000-0000-000000000008', 'Actualizar antivirus en ventas',          'La base de firmas del antivirus está desactualizada.',               3, 1, datetime('now', '-8 days'),   datetime('now', '-8 days'),   '11111111-1111-1111-1111-111111111111');

INSERT INTO Comments (Id, TicketId, Text, CreatedAt, CreatedById) VALUES
    ('C0000000-0000-0000-0000-000000000001', 'A0000000-0000-0000-0000-000000000003', 'Infraestructura revisa los logs del servidor.',        datetime('now', '-30 hours'), '22222222-2222-2222-2222-222222222222'),
    ('C0000000-0000-0000-0000-000000000002', 'A0000000-0000-0000-0000-000000000003', 'Se encontró un error de conexión a la base de datos.', datetime('now', '-20 hours'), '33333333-3333-3333-3333-333333333333'),
    ('C0000000-0000-0000-0000-000000000003', 'A0000000-0000-0000-0000-000000000001', 'Se pidió el log del cliente VPN.',                     datetime('now', '-4 hours'),  '22222222-2222-2222-2222-222222222222'),
    ('C0000000-0000-0000-0000-000000000004', 'A0000000-0000-0000-0000-000000000006', 'Se reinstaló el perfil de Outlook.',                   datetime('now', '-8 days'),   '11111111-1111-1111-1111-111111111111');
