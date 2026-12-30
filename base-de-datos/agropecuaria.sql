/* ============================================================
   Agropecuaria - base de datos completa (SQL Server 2008 R2 o posterior)
   Crea la base, las tablas, las reglas, las vistas y datos de EJEMPLO.
   Todos los empleados, campos e importes son inventados.

   Con sqlcmd:  sqlcmd -S .\SQLEXPRESS -E -b -f 65001 -i agropecuaria.sql
   Si la base ya existe, el script se detiene sin tocarla.
   ============================================================ */
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF DB_ID(N'Agropecuaria') IS NOT NULL
BEGIN
    RAISERROR('La base Agropecuaria ya existe. No se hizo ningun cambio.', 16, 1);
    SET NOEXEC ON; -- evita que se ejecute el resto del script
END
GO
CREATE DATABASE Agropecuaria;
GO
USE Agropecuaria;
GO

/* ---------------------- TABLAS ---------------------- */
CREATE TABLE dbo.CAMPO
(
    COD_CAMPO int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CAMPO PRIMARY KEY,
    NOMBRE    varchar(80) NOT NULL,
    UBICACION varchar(80) NULL
);

CREATE TABLE dbo.PUESTO_TRABAJO
(
    COD_PUESTO    int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PUESTO_TRABAJO PRIMARY KEY,
    NOMBRE_PUESTO varchar(80) NOT NULL,
    JORNAL        decimal(18,2) NOT NULL CONSTRAINT CK_PUESTO_JORNAL CHECK (JORNAL >= 0)
);

CREATE TABLE dbo.MESES
(
    COD_MESES int NOT NULL CONSTRAINT PK_MESES PRIMARY KEY CONSTRAINT CK_MESES CHECK (COD_MESES BETWEEN 1 AND 12),
    MES       varchar(20) NOT NULL
);

CREATE TABLE dbo.AÑOS
(
    COD_AÑOS int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AÑOS PRIMARY KEY,
    AÑOS     int NOT NULL CONSTRAINT UQ_AÑOS UNIQUE CONSTRAINT CK_AÑOS CHECK (AÑOS BETWEEN 2000 AND 2100)
);

CREATE TABLE dbo.EMPLEADOS
(
    COD_EMPLEADOS int IDENTITY(1,1) NOT NULL CONSTRAINT PK_EMPLEADOS PRIMARY KEY,
    LEGAJO        int NOT NULL CONSTRAINT UQ_EMPLEADOS_LEGAJO UNIQUE,
    NOMBRE        varchar(80) NOT NULL,
    APELLIDO      varchar(80) NOT NULL,
    DNI           varchar(15) NOT NULL CONSTRAINT UQ_EMPLEADOS_DNI UNIQUE,
    TELEFONO      varchar(30) NULL,
    DIRECCION     varchar(80) NULL,
    COD_PUESTO    int NOT NULL CONSTRAINT FK_EMPLEADOS_PUESTO REFERENCES dbo.PUESTO_TRABAJO (COD_PUESTO)
);

/* Forma de cobro con vigencia. Siempre empieza un dia 1, asi que cada mes
   tiene una sola forma de cobro y ningun dia se paga dos veces.
   Q = quincenal, M = mensual */
CREATE TABLE dbo.FORMA_COBRO_EMPLEADO
(
    COD_EMPLEADOS int NOT NULL CONSTRAINT FK_FORMA_COBRO_EMPLEADO REFERENCES dbo.EMPLEADOS (COD_EMPLEADOS),
    DESDE         date NOT NULL CONSTRAINT CK_FORMA_COBRO_DESDE CHECK (DAY(DESDE) = 1),
    FORMA_COBRO   char(1) NOT NULL CONSTRAINT CK_FORMA_COBRO CHECK (FORMA_COBRO IN ('Q', 'M')),
    CONSTRAINT PK_FORMA_COBRO_EMPLEADO PRIMARY KEY (COD_EMPLEADOS, DESDE)
);

/* Campo habitual del empleado (uno como maximo). El campo de cada jornada esta en REGISTRO. */
CREATE TABLE dbo.INTERMEDIO
(
    COD_INTERMEDIO int IDENTITY(1,1) NOT NULL CONSTRAINT PK_INTERMEDIO PRIMARY KEY,
    COD_EMPLEADOS  int NOT NULL CONSTRAINT UQ_INTERMEDIO_EMPLEADO UNIQUE
                                CONSTRAINT FK_INTERMEDIO_EMPLEADO REFERENCES dbo.EMPLEADOS (COD_EMPLEADOS),
    COD_CAMPO      int NOT NULL CONSTRAINT FK_INTERMEDIO_CAMPO REFERENCES dbo.CAMPO (COD_CAMPO)
);

/* El mes, el año y la quincena se calculan desde FECHA: no se pueden contradecir. */
CREATE TABLE dbo.REGISTRO
(
    COD_REGISTRO     int IDENTITY(1,1) NOT NULL CONSTRAINT PK_REGISTRO PRIMARY KEY,
    COD_EMPLEADOS    int NOT NULL CONSTRAINT FK_REGISTRO_EMPLEADO REFERENCES dbo.EMPLEADOS (COD_EMPLEADOS),
    COD_CAMPO        int NOT NULL CONSTRAINT FK_REGISTRO_CAMPO REFERENCES dbo.CAMPO (COD_CAMPO),
    FECHA            date NOT NULL,
    JORNADA_COMPLETA bit NOT NULL,
    HORAS_EXTRAS     decimal(5,2) NOT NULL CONSTRAINT DF_REGISTRO_HORAS DEFAULT (0)
                                  CONSTRAINT CK_REGISTRO_HORAS CHECK (HORAS_EXTRAS BETWEEN 0 AND 16),
    COD_MESES        AS (MONTH(FECHA)) PERSISTED,
    AÑO              AS (YEAR(FECHA)) PERSISTED,
    PRIMER_QUINCENA  AS (CONVERT(bit, CASE WHEN DAY(FECHA) <= 15 THEN 1 ELSE 0 END)) PERSISTED,
    CONSTRAINT UQ_REGISTRO UNIQUE (COD_EMPLEADOS, FECHA, COD_CAMPO)
);

/* PERIODO: 0 = mensual, 1 = primera quincena, 2 = segunda quincena */
CREATE TABLE dbo.EXTRAS
(
    COD_EXTRAS    int IDENTITY(1,1) NOT NULL CONSTRAINT PK_EXTRAS PRIMARY KEY,
    COD_EMPLEADOS int NOT NULL CONSTRAINT FK_EXTRAS_EMPLEADO REFERENCES dbo.EMPLEADOS (COD_EMPLEADOS),
    COD_AÑOS      int NOT NULL CONSTRAINT FK_EXTRAS_AÑOS REFERENCES dbo.AÑOS (COD_AÑOS),
    COD_MESES     int NOT NULL CONSTRAINT FK_EXTRAS_MESES REFERENCES dbo.MESES (COD_MESES),
    PERIODO       tinyint NOT NULL CONSTRAINT CK_EXTRAS_PERIODO CHECK (PERIODO IN (0, 1, 2)),
    FECHA         date NOT NULL,
    VIATICO       decimal(18,2) NOT NULL CONSTRAINT DF_EXTRAS_VIATICO DEFAULT (0) CONSTRAINT CK_EXTRAS_VIATICO CHECK (VIATICO >= 0),
    NAFTA         decimal(18,2) NOT NULL CONSTRAINT DF_EXTRAS_NAFTA DEFAULT (0) CONSTRAINT CK_EXTRAS_NAFTA CHECK (NAFTA >= 0),
    PULVERIZADORA decimal(18,2) NOT NULL CONSTRAINT DF_EXTRAS_PULV DEFAULT (0) CONSTRAINT CK_EXTRAS_PULV CHECK (PULVERIZADORA >= 0)
);

CREATE TABLE dbo.DESCUENTOS
(
    COD_DESCUENTOS int IDENTITY(1,1) NOT NULL CONSTRAINT PK_DESCUENTOS PRIMARY KEY,
    COD_EMPLEADOS  int NOT NULL CONSTRAINT FK_DESCUENTOS_EMPLEADO REFERENCES dbo.EMPLEADOS (COD_EMPLEADOS),
    COD_AÑOS       int NOT NULL CONSTRAINT FK_DESCUENTOS_AÑOS REFERENCES dbo.AÑOS (COD_AÑOS),
    COD_MESES      int NOT NULL CONSTRAINT FK_DESCUENTOS_MESES REFERENCES dbo.MESES (COD_MESES),
    PERIODO        tinyint NOT NULL CONSTRAINT CK_DESCUENTOS_PERIODO CHECK (PERIODO IN (0, 1, 2)),
    FECHA          date NOT NULL,
    PRESTAMOS      decimal(18,2) NOT NULL CONSTRAINT DF_DESC_PRESTAMOS DEFAULT (0) CONSTRAINT CK_DESC_PRESTAMOS CHECK (PRESTAMOS >= 0),
    ADELANTOS      decimal(18,2) NOT NULL CONSTRAINT DF_DESC_ADELANTOS DEFAULT (0) CONSTRAINT CK_DESC_ADELANTOS CHECK (ADELANTOS >= 0),
    TRANSFERENCIA  decimal(18,2) NOT NULL CONSTRAINT DF_DESC_TRANSF DEFAULT (0) CONSTRAINT CK_DESC_TRANSF CHECK (TRANSFERENCIA >= 0)
);

/* Faltas, una por empleado y dia. Una injustificada quita el presentismo del periodo de pago.
   MOTIVO no debe incluir datos medicos. */
CREATE TABLE dbo.AUSENCIAS
(
    COD_AUSENCIAS int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AUSENCIAS PRIMARY KEY,
    COD_EMPLEADOS int NOT NULL CONSTRAINT FK_AUSENCIAS_EMPLEADO REFERENCES dbo.EMPLEADOS (COD_EMPLEADOS),
    FECHA         date NOT NULL,
    JUSTIFICADA   bit NOT NULL,
    MOTIVO        varchar(100) NULL,
    CONSTRAINT UQ_AUSENCIAS UNIQUE (COD_EMPLEADOS, FECHA)
);

/* Porcentaje de presentismo con vigencia. Cada periodo usa el que rige en su primer dia.
   Para cambiarlo se agrega una fila con la fecha nueva; no se modifica la anterior. */
CREATE TABLE dbo.PRESENTISMO_PORCENTAJE
(
    DESDE      date NOT NULL CONSTRAINT PK_PRESENTISMO_PORCENTAJE PRIMARY KEY,
    PORCENTAJE decimal(5,2) NOT NULL CONSTRAINT CK_PRESENTISMO_PORCENTAJE CHECK (PORCENTAJE BETWEEN 0 AND 100)
);

CREATE INDEX IX_EXTRAS_PERIODO ON dbo.EXTRAS (COD_EMPLEADOS, COD_AÑOS, COD_MESES, PERIODO);
CREATE INDEX IX_DESCUENTOS_PERIODO ON dbo.DESCUENTOS (COD_EMPLEADOS, COD_AÑOS, COD_MESES, PERIODO);
GO

/* ---------------------- REGLAS ---------------------- */
-- Forma de cobro vigente de un empleado en una fecha
CREATE FUNCTION dbo.fn_FormaCobro (@COD_EMPLEADOS int, @FECHA date)
RETURNS char(1)
AS
BEGIN
    RETURN (SELECT TOP (1) FORMA_COBRO
            FROM dbo.FORMA_COBRO_EMPLEADO
            WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND DESDE <= @FECHA
            ORDER BY DESDE DESC);
END
GO

/* Cambia la forma de cobro. Si el mes actual ya tiene movimientos, el cambio
   rige desde el dia 1 del mes siguiente; si no, desde el dia 1 de este mes. */
CREATE PROCEDURE dbo.usp_CambiarFormaCobro
    @COD_EMPLEADOS int,
    @FORMA_COBRO   char(1),
    @HOY           date = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ultima char(1), @mes date, @desde date;

    SELECT TOP (1) @ultima = FORMA_COBRO
    FROM dbo.FORMA_COBRO_EMPLEADO
    WHERE COD_EMPLEADOS = @COD_EMPLEADOS
    ORDER BY DESDE DESC;

    IF @ultima IS NULL -- empleado nuevo
    BEGIN
        INSERT INTO dbo.FORMA_COBRO_EMPLEADO (COD_EMPLEADOS, DESDE, FORMA_COBRO)
        VALUES (@COD_EMPLEADOS, '20000101', @FORMA_COBRO);
        RETURN;
    END

    IF @ultima = @FORMA_COBRO RETURN;

    SET @HOY = ISNULL(@HOY, GETDATE());
    SET @mes = DATEADD(day, 1 - DAY(@HOY), @HOY);
    SET @desde = @mes;

    IF EXISTS (SELECT 1 FROM dbo.REGISTRO
               WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND FECHA >= @mes AND FECHA < DATEADD(month, 1, @mes))
       OR EXISTS (SELECT 1 FROM dbo.EXTRAS x JOIN dbo.AÑOS a ON a.COD_AÑOS = x.COD_AÑOS
                  WHERE x.COD_EMPLEADOS = @COD_EMPLEADOS AND a.AÑOS = YEAR(@mes) AND x.COD_MESES = MONTH(@mes))
       OR EXISTS (SELECT 1 FROM dbo.DESCUENTOS d JOIN dbo.AÑOS a ON a.COD_AÑOS = d.COD_AÑOS
                  WHERE d.COD_EMPLEADOS = @COD_EMPLEADOS AND a.AÑOS = YEAR(@mes) AND d.COD_MESES = MONTH(@mes))
        SET @desde = DATEADD(month, 1, @mes);

    DELETE FROM dbo.FORMA_COBRO_EMPLEADO WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND DESDE >= @desde;

    IF ISNULL(dbo.fn_FormaCobro(@COD_EMPLEADOS, @desde), '') <> @FORMA_COBRO
        INSERT INTO dbo.FORMA_COBRO_EMPLEADO (COD_EMPLEADOS, DESDE, FORMA_COBRO)
        VALUES (@COD_EMPLEADOS, @desde, @FORMA_COBRO);
END
GO

/* Un quincenal solo admite periodo 1 o 2; un mensual, solo 0.
   Se controla al cargar o cambiar el periodo, no al corregir un importe. */
CREATE TRIGGER dbo.TR_EXTRAS_PERIODO ON dbo.EXTRAS AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.AÑOS a ON a.COD_AÑOS = i.COD_AÑOS
               LEFT JOIN deleted d ON d.COD_EXTRAS = i.COD_EXTRAS AND d.COD_EMPLEADOS = i.COD_EMPLEADOS
                    AND d.COD_AÑOS = i.COD_AÑOS AND d.COD_MESES = i.COD_MESES AND d.PERIODO = i.PERIODO
               WHERE d.COD_EXTRAS IS NULL
                 AND CASE WHEN i.PERIODO = 0 THEN 'M' ELSE 'Q' END <>
                     ISNULL(dbo.fn_FormaCobro(i.COD_EMPLEADOS, DATEADD(month, (a.AÑOS - 1900) * 12 + i.COD_MESES - 1, 0)), ''))
    BEGIN
        RAISERROR('El período no corresponde a la forma de cobro del empleado en ese mes.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO
CREATE TRIGGER dbo.TR_DESCUENTOS_PERIODO ON dbo.DESCUENTOS AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.AÑOS a ON a.COD_AÑOS = i.COD_AÑOS
               LEFT JOIN deleted d ON d.COD_DESCUENTOS = i.COD_DESCUENTOS AND d.COD_EMPLEADOS = i.COD_EMPLEADOS
                    AND d.COD_AÑOS = i.COD_AÑOS AND d.COD_MESES = i.COD_MESES AND d.PERIODO = i.PERIODO
               WHERE d.COD_DESCUENTOS IS NULL
                 AND CASE WHEN i.PERIODO = 0 THEN 'M' ELSE 'Q' END <>
                     ISNULL(dbo.fn_FormaCobro(i.COD_EMPLEADOS, DATEADD(month, (a.AÑOS - 1900) * 12 + i.COD_MESES - 1, 0)), ''))
    BEGIN
        RAISERROR('El período no corresponde a la forma de cobro del empleado en ese mes.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO

-- Un mismo dia no puede tener falta y jornada completa. Con media jornada si puede haber falta.
CREATE TRIGGER dbo.TR_AUSENCIAS_JORNADA ON dbo.AUSENCIAS AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.REGISTRO r ON r.COD_EMPLEADOS = i.COD_EMPLEADOS AND r.FECHA = i.FECHA
               WHERE r.JORNADA_COMPLETA = 1)
    BEGIN
        RAISERROR('El empleado tiene una jornada completa cargada ese día. Corrija la jornada antes de cargar la falta.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO
CREATE TRIGGER dbo.TR_REGISTRO_AUSENCIA ON dbo.REGISTRO AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.AUSENCIAS a ON a.COD_EMPLEADOS = i.COD_EMPLEADOS AND a.FECHA = i.FECHA
               WHERE i.JORNADA_COMPLETA = 1)
    BEGIN
        RAISERROR('El empleado tiene una falta cargada ese día. Corrija la falta antes de cargar una jornada completa.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO

/* ---------------------- VISTAS ---------------------- */
-- LEFT JOIN: un empleado sin campo asignado tambien aparece
CREATE VIEW dbo.Vista_Empleados
AS
SELECT e.COD_EMPLEADOS, e.NOMBRE, e.APELLIDO, e.COD_PUESTO, e.LEGAJO, e.TELEFONO, e.DNI, e.DIRECCION,
       p.NOMBRE_PUESTO, p.JORNAL,
       i.COD_INTERMEDIO, i.COD_CAMPO, c.NOMBRE AS NOMBRE_CAMPO, c.UBICACION,
       u.FORMA_COBRO, -- la ultima elegida (puede regir desde el mes proximo)
       CASE u.FORMA_COBRO WHEN 'M' THEN 'Mensual' ELSE 'Quincenal' END
         + CASE WHEN u.DESDE > GETDATE() THEN ' desde ' + CONVERT(varchar(10), u.DESDE, 103) ELSE '' END AS FORMA_COBRO_NOMBRE
FROM dbo.EMPLEADOS e
JOIN dbo.PUESTO_TRABAJO p ON p.COD_PUESTO = e.COD_PUESTO
LEFT JOIN dbo.INTERMEDIO i ON i.COD_EMPLEADOS = e.COD_EMPLEADOS
LEFT JOIN dbo.CAMPO c ON c.COD_CAMPO = i.COD_CAMPO
OUTER APPLY (SELECT TOP (1) f.FORMA_COBRO, f.DESDE
             FROM dbo.FORMA_COBRO_EMPLEADO f
             WHERE f.COD_EMPLEADOS = e.COD_EMPLEADOS
             ORDER BY f.DESDE DESC) u;
GO
CREATE VIEW dbo.Vista_Registro
AS
SELECT r.COD_REGISTRO, r.COD_EMPLEADOS, r.COD_CAMPO, r.COD_MESES, r.PRIMER_QUINCENA, r.FECHA,
       r.JORNADA_COMPLETA, r.HORAS_EXTRAS, e.LEGAJO, e.APELLIDO, e.NOMBRE,
       m.MES, c.NOMBRE AS NOMBRE_CAMPO, c.UBICACION, a.COD_AÑOS, r.AÑO AS AÑOS
FROM dbo.REGISTRO r
JOIN dbo.EMPLEADOS e ON e.COD_EMPLEADOS = r.COD_EMPLEADOS
JOIN dbo.CAMPO c ON c.COD_CAMPO = r.COD_CAMPO
JOIN dbo.MESES m ON m.COD_MESES = r.COD_MESES
LEFT JOIN dbo.AÑOS a ON a.AÑOS = r.AÑO;
GO
CREATE VIEW dbo.Vista_Extras
AS
SELECT x.COD_EXTRAS, x.VIATICO, x.NAFTA, x.PULVERIZADORA, x.FECHA, x.COD_EMPLEADOS,
       e.LEGAJO, e.APELLIDO, e.NOMBRE, x.COD_MESES, m.MES, x.COD_AÑOS, a.AÑOS, x.PERIODO,
       CASE x.PERIODO WHEN 1 THEN '1.ª quincena' WHEN 2 THEN '2.ª quincena' ELSE 'Mensual' END AS PERIODO_NOMBRE
FROM dbo.EXTRAS x
JOIN dbo.EMPLEADOS e ON e.COD_EMPLEADOS = x.COD_EMPLEADOS
JOIN dbo.MESES m ON m.COD_MESES = x.COD_MESES
JOIN dbo.AÑOS a ON a.COD_AÑOS = x.COD_AÑOS;
GO
CREATE VIEW dbo.Vista_Descuentos
AS
SELECT d.COD_DESCUENTOS, d.PRESTAMOS, d.ADELANTOS, d.TRANSFERENCIA, d.FECHA, d.COD_EMPLEADOS,
       e.LEGAJO, e.APELLIDO, e.NOMBRE, d.COD_MESES, m.MES, d.COD_AÑOS, a.AÑOS, d.PERIODO,
       CASE d.PERIODO WHEN 1 THEN '1.ª quincena' WHEN 2 THEN '2.ª quincena' ELSE 'Mensual' END AS PERIODO_NOMBRE
FROM dbo.DESCUENTOS d
JOIN dbo.EMPLEADOS e ON e.COD_EMPLEADOS = d.COD_EMPLEADOS
JOIN dbo.MESES m ON m.COD_MESES = d.COD_MESES
JOIN dbo.AÑOS a ON a.COD_AÑOS = d.COD_AÑOS;
GO
CREATE VIEW dbo.Vista_Ausencias
AS
SELECT f.COD_AUSENCIAS, f.COD_EMPLEADOS, f.FECHA, f.JUSTIFICADA, f.MOTIVO, e.LEGAJO, e.APELLIDO, e.NOMBRE
FROM dbo.AUSENCIAS f
JOIN dbo.EMPLEADOS e ON e.COD_EMPLEADOS = f.COD_EMPLEADOS;
GO

/* ---------------------- DATOS DE EJEMPLO (inventados) ---------------------- */
INSERT INTO dbo.MESES (COD_MESES, MES) VALUES
(1,'Enero'),(2,'Febrero'),(3,'Marzo'),(4,'Abril'),(5,'Mayo'),(6,'Junio'),
(7,'Julio'),(8,'Agosto'),(9,'Septiembre'),(10,'Octubre'),(11,'Noviembre'),(12,'Diciembre');

INSERT INTO dbo.AÑOS (AÑOS) VALUES (2024),(2025),(2026),(2027),(2028),(2029),(2030),(2031),(2032),(2033),(2034),(2035);

INSERT INTO dbo.CAMPO (NOMBRE, UBICACION) VALUES
('Campo Ejemplo Norte','Localidad Ficticia A'),
('Campo Ejemplo Sur','Localidad Ficticia B'),
('Campo Ejemplo Este','Localidad Ficticia C');

INSERT INTO dbo.PUESTO_TRABAJO (NOMBRE_PUESTO, JORNAL) VALUES
('Peón general', 8000), ('Tractorista', 12000), ('Encargado', 16000);

INSERT INTO dbo.EMPLEADOS (LEGAJO, NOMBRE, APELLIDO, DNI, TELEFONO, DIRECCION, COD_PUESTO) VALUES
(1001,'Ana','Ejemplo','00000001','000-0001','Calle Falsa 1',1),
(1002,'Bruno','Muestra','00000002','000-0002','Calle Falsa 2',2),
(1003,'Carla','D''Prueba','00000003','000-0003','Calle Falsa 3',1),
(1004,'Darío','Ficticio','00000004','000-0004','Calle Falsa 4',3),
(1005,'Elena','Demo','00000005','000-0005','Calle Falsa 5',2),
(1006,'Fabián','Modelo','00000006','000-0006','Calle Falsa 6',1);

-- 1004 cobra por mes; el resto, por quincena
INSERT INTO dbo.FORMA_COBRO_EMPLEADO (COD_EMPLEADOS, DESDE, FORMA_COBRO)
SELECT COD_EMPLEADOS, '20000101', CASE WHEN LEGAJO = 1004 THEN 'M' ELSE 'Q' END FROM dbo.EMPLEADOS;

-- 1006 queda sin campo asignado a proposito
INSERT INTO dbo.INTERMEDIO (COD_EMPLEADOS, COD_CAMPO)
SELECT COD_EMPLEADOS, (LEGAJO % 3) + 1 FROM dbo.EMPLEADOS WHERE LEGAJO <> 1006;

INSERT INTO dbo.PRESENTISMO_PORCENTAJE (DESDE, PORCENTAJE) VALUES ('20000101', 5);

-- 1002 pierde el presentismo de la 1.a quincena de diciembre; 1003 lo conserva (falta justificada)
INSERT INTO dbo.AUSENCIAS (COD_EMPLEADOS, FECHA, JUSTIFICADA, MOTIVO)
SELECT e.COD_EMPLEADOS, v.FECHA, v.JUSTIFICADA, v.MOTIVO
FROM (VALUES (1002,'20261203',0,'Sin aviso'),
             (1003,'20261217',1,'Trámite personal')) v(LEGAJO,FECHA,JUSTIFICADA,MOTIVO)
JOIN dbo.EMPLEADOS e ON e.LEGAJO = v.LEGAJO;

-- Jornadas de lunes a viernes del 1/11/2026 al 31/12/2026, salvo los dias con falta
INSERT INTO dbo.REGISTRO (COD_EMPLEADOS, COD_CAMPO, FECHA, JORNADA_COMPLETA, HORAS_EXTRAS)
SELECT e.COD_EMPLEADOS, i.COD_CAMPO, f.FECHA,
       CASE WHEN (DAY(f.FECHA) + e.LEGAJO) % 9 = 0 THEN 0 ELSE 1 END,
       CASE WHEN (DAY(f.FECHA) + e.LEGAJO) % 7 = 0 THEN 2 ELSE 0 END
FROM dbo.EMPLEADOS e
JOIN dbo.INTERMEDIO i ON i.COD_EMPLEADOS = e.COD_EMPLEADOS
CROSS JOIN (SELECT DATEADD(day, d.n * 10 + u.n, CONVERT(date, '20261101')) AS FECHA
            FROM (VALUES (0),(1),(2),(3),(4),(5),(6)) d(n)
            CROSS JOIN (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) u(n)) f
WHERE f.FECHA <= '20261231'
  AND DATEDIFF(day, '19000101', f.FECHA) % 7 < 5 -- el 1/1/1900 fue lunes
  AND NOT EXISTS (SELECT 1 FROM dbo.AUSENCIAS a WHERE a.COD_EMPLEADOS = e.COD_EMPLEADOS AND a.FECHA = f.FECHA)
ORDER BY f.FECHA, e.COD_EMPLEADOS;

INSERT INTO dbo.EXTRAS (COD_EMPLEADOS, COD_AÑOS, COD_MESES, PERIODO, FECHA, VIATICO, NAFTA, PULVERIZADORA)
SELECT e.COD_EMPLEADOS, a.COD_AÑOS, 12, v.PERIODO, v.FECHA, v.VIATICO, v.NAFTA, v.PULV
FROM (VALUES (1001,1,'20261210',5000,0,0),
             (1001,2,'20261222',3000,2000,0),
             (1002,1,'20261211',0,4500,6000),
             (1004,0,'20261218',10000,8000,0)) v(LEGAJO,PERIODO,FECHA,VIATICO,NAFTA,PULV)
JOIN dbo.EMPLEADOS e ON e.LEGAJO = v.LEGAJO
JOIN dbo.AÑOS a ON a.AÑOS = 2026;

INSERT INTO dbo.DESCUENTOS (COD_EMPLEADOS, COD_AÑOS, COD_MESES, PERIODO, FECHA, PRESTAMOS, ADELANTOS, TRANSFERENCIA)
SELECT e.COD_EMPLEADOS, a.COD_AÑOS, 12, v.PERIODO, v.FECHA, v.PREST, v.ADEL, v.TRANSF
FROM (VALUES (1001,1,'20261207',0,10000,0),
             (1001,2,'20261221',0,15000,0),
             (1003,2,'20261218',5000,0,0),
             (1004,0,'20261215',0,40000,20000)) v(LEGAJO,PERIODO,FECHA,PREST,ADEL,TRANSF)
JOIN dbo.EMPLEADOS e ON e.LEGAJO = v.LEGAJO
JOIN dbo.AÑOS a ON a.AÑOS = 2026;
GO
SET NOEXEC OFF;
GO
