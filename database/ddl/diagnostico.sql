CREATE TABLE IF NOT EXISTS diagnostico (
    id_diagnostico INTEGER PRIMARY KEY AUTOINCREMENT,
    paciente_id INTEGER NOT NULL,
    patalogia TEXT NOT NULL,
    numero_terapias INTEGER NOT NULL,
    sesion TEXT NOT NULL,
    fecha_alta DATE NOT NULL
);