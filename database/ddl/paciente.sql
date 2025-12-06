CREATE TABLE IF NOT EXISTS paciente (
    id_paciente INTEGER PRIMARY KEY AUTOINCREMENT,
    tipo_documento TEXT NOT NULL,
    numero_documento TEXT NOT NULL,
    fecha_nacimiento TEXT NOT NULL,
    nombre TEXT NOT NULL,
    UNIQUE (tipo_documento, numero_documento)
);