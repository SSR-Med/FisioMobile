# Overview

Este proyecto consiste en la administración de pacientes. Donde cada paciente tendrá su información personal, cada paciente podrá tener una lista de diagnosticos. Cada diagnostico tiene una lista de sesiones (que sería los días a los cuales debe de asistir la persona).

# Parametros

Ahora mismo la aplicación tiene 2 parametros donde el usuario lo puede modificar:

1. tipo_documento: El usuario puede agregar o eliminar documentos. Ejemplos: CEDULA DE CIUDADANIA, PASAPORTE.
2. patologia: El usuario puede agregar o eliminar patologias.

# Pacientes

Ahora mismo es un CRUD para los pacientes. El usuario puede crear, modificar, eliminar y buscar pacientes. Ten en cuenta que para la busqueda dentro del get se maneja paginación

# Diagnostico

Ahora mismo es un crud de los diagnosticos. Se requiere de un paciente para crear un diagnostico

# Sesion

Ahora mismo es un crud de sesion. Se requiere de un diagnostico y paciente para crear una sesion. Tambien ten en cuenta que se pueden confirmar o desconfirmar sesiones
