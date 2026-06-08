# Sistema de Salud Mbororé - Gestión de Consultorios Médicos

Este proyecto es un **Sistema de Gestión de Salud** diseñado para la administración de consultorios médicos, turnos, atención clínica, facturación y reportes estadísticos. Está desarrollado bajo una arquitectura de **3 capas (N-Capas)** en **Visual Basic 2010 (VB.NET)** y con una base de datos relacional normalizada en **Tercera Forma Normal (3FN)** implementada en **MariaDB / MySQL**.

El desarrollo cumple estrictamente con los requisitos académicos de la materia **Análisis de Datos con Programación** dictada por el **Prof. Altamirano**.

---

## 📐 Arquitectura del Software (N-Capas)

El sistema está organizado en tres capas desacopladas para garantizar la mantenibilidad, extensibilidad y facilidad de pruebas:

1. **`CapaEntidad`**: Contiene las clases de dominio (POCOs) que representan las tablas de la base de datos (por ejemplo, `entPersona`, `entPaciente`, `entTurno`, `entCobro`, etc.). Estas clases solo contienen propiedades y no tienen lógica de acceso a datos ni de interfaz.
2. **`CapaDatos`**: Encapsula todas las sentencias SQL y la lógica de acceso a la base de datos MariaDB (clases como `clsPacienteDatos`, `clsTurnoDatos`, etc.). Utiliza el conector nativo `MySql.Data.dll` y gestiona la apertura, cierre y transacciones de base de datos a través del módulo de conexión centralizado.
3. **`CapaPresentacion`**: Interfaz de usuario gráfica desarrollada en **Windows Forms**. Se comunica exclusivamente con la Capa de Datos a través de objetos de la Capa de Entidad. Implementa restricciones de vistas y acciones según el rol del usuario logueado.

---

## 🗃️ Base de Datos Normalizada (3FN)

La base de datos relacional `SistemaSaludMborore` está normalizada en **Tercera Forma Normal (3FN)** para eliminar la redundancia de datos e inconsistencias. 

### Tabla de Relaciones Clave:
* **`persona`**: Tabla central que almacena datos personales (DNI, nombres, datos de contacto) y la foto de perfil en formato binario `LONGBLOB`.
* **`usuario`**: Almacena credenciales de acceso, contraseñas y roles, relacionándose con la tabla `persona` mediante una relación 1:1.
* **`paciente`**, **`profesional`**, y **`secretaria`**: Subtablas que heredan o se vinculan mediante clave foránea a `persona` para guardar información específica de su rol (ej., historia clínica en paciente, matrícula y especialidad en profesional, turno horario en secretaria).
* **`acompanante`**: Relación 1:N con `paciente` para registrar datos de emergencia o ingreso policial.
* **`turno`**: Tabla transaccional que une al `paciente` con el `profesional` asignándole fecha, hora, estado y motivo de la consulta.
* **`consulta`**: Almacena el historial clínico (síntomas, diagnósticos, recetas) con relación 1:1 respecto a un `turno` ya atendido.
* **`cobro`**: Registra la facturación y los métodos de pago (Efectivo, Tarjeta, Transferencia, Obra Social) de cada consulta.

---

## 🌟 Características Destacadas e Implementaciones Especiales

### 1. Control de Seguridad y Permisos basados en Roles (RBAC)
Al iniciar sesión, el sistema valida el rol (`Administrador`, `Secretaria`, `Profesional`, `Paciente`) y el estado (`Activo = True`). El contenedor MDI principal (`frmPrincipal`) restringe dinámicamente el acceso a los módulos en tiempo de ejecución.

### 2. Validación de Disponibilidad Horaria (Choques de Turnos)
El sistema impide que un profesional sea agendado para dos citas distintas en la misma fecha y hora, validando la disponibilidad de la agenda mediante consultas SQL agrupadas antes de insertar el registro en la tabla `turno`.

### 3. Ocultamiento Automático de IDs Sensibles
En todas las grillas de datos (`DataGridView`), las columnas que representan IDs y llaves primarias (`id_turno`, `id_persona`, etc.) son ocultadas en tiempo de ejecución mediante código para cumplir con las directivas de seguridad visual y de experiencia de usuario.

### 4. Compresión Inteligente de Archivos (Fotos de Perfil)
Para optimizar el almacenamiento en la base de datos y evitar problemas de límite de paquetes (`max_allowed_packet`), la aplicación incluye una función de procesamiento gráfico (`RedimensionarImagen`) que reduce proporcionalmente cualquier foto cargada a un tamaño máximo de **300x300 píxeles** y la convierte en un JPEG comprimido de apenas ~20KB antes de guardarla como un arreglo de bytes en la columna `LONGBLOB` de la base de datos.

### 5. Impresión Oficial de Remitos y Comprobantes
A través del control `PrintDocument` y la interfaz gráfica de `PrintPreviewDialog`, el sistema simula e imprime de forma profesional:
* El remito de cobro detallado de la consulta.
* La ficha acumulada de la Historia Clínica del Paciente con todas sus evoluciones médicas.

### 6. Copias de Seguridad (Backups)
El Administrador puede exportar un respaldo completo de la base de datos en formato `.sql` directamente desde el menú principal utilizando el utilitario `mysqldump` integrado con XAMPP.

---

## 🔑 Cuentas de Acceso para Pruebas (Seed Data)

* **Administrador**: `admin` / clave: `admin123`
* **Secretaria**: `laura.g` / clave: `secre123`
* **Médico (Profesional)**: `carlos.l` / clave: `medico123`
* **Paciente**: `juan.perez` / clave: `paciente123`

---

## 💻 Requisitos del Sistema y Ejecución

* **Sistema Operativo**: Windows (compatible con .NET Framework 4.0 Client Profile o superior).
* **Base de Datos**: MariaDB / MySQL (puerto de conexión configurable en `Conexion.vb`).
* **Compilación**: Visual Studio 2010 o superior.
