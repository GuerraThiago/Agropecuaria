/* ============================================================
   Agropecuaria - actualiza la base de la primera version a la version final.
   Conserva todos los datos. Hacer antes una copia de seguridad.

   Con sqlcmd:  sqlcmd -S .\SQLEXPRESS -E -b -I -f 65001 -i actualizar-base.sql
   Si la base ya esta actualizada, o si un paso falla, no cambia nada.
   Para una instalacion nueva alcanza con agropecuaria.sql.
   ============================================================ */
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO
IF DB_ID(N'Agropecuaria') IS NULL
BEGIN
    RAISERROR('No existe la base Agropecuaria. Use agropecuaria.sql.', 16, 1);
    SET NOEXEC ON;
END
GO
USE Agropecuaria;
GO
IF OBJECT_ID(N'dbo.LIQUIDACION') IS NOT NULL
BEGIN
    RAISERROR('La base ya esta actualizada. No se hizo ningun cambio.', 16, 1);
    SET NOEXEC ON;
END
GO
IF EXISTS (SELECT 1 FROM dbo.CAMPO GROUP BY NOMBRE HAVING COUNT(*) > 1)
   OR EXISTS (SELECT 1 FROM dbo.PUESTO_TRABAJO GROUP BY NOMBRE_PUESTO HAVING COUNT(*) > 1)
   OR EXISTS (SELECT 1 FROM dbo.PUESTO_TRABAJO WHERE JORNAL <= 0)
   OR EXISTS (SELECT 1 FROM dbo.REGISTRO GROUP BY COD_EMPLEADOS, FECHA
              HAVING SUM(CASE WHEN JORNADA_COMPLETA = 1 THEN 2 ELSE 1 END) > 2 OR SUM(HORAS_EXTRAS) > 16)
BEGIN
    RAISERROR('Antes de actualizar, corrija los campos o puestos repetidos, los jornales en cero y los dias con mas de una jornada.', 16, 1);
    SET NOEXEC ON;
END
GO
-- Todo dentro de una transaccion. Si un paso falla, los siguientes no se ejecutan.
BEGIN TRANSACTION;
GO
-- Las reglas y las vistas se vuelven a crear mas abajo
DROP TRIGGER dbo.TR_EXTRAS_PERIODO, dbo.TR_DESCUENTOS_PERIODO, dbo.TR_AUSENCIAS_JORNADA, dbo.TR_REGISTRO_AUSENCIA;
DROP VIEW dbo.Vista_Empleados, dbo.Vista_Registro, dbo.Vista_Extras, dbo.Vista_Descuentos, dbo.Vista_Ausencias;
DROP PROCEDURE dbo.usp_CambiarFormaCobro;
DROP FUNCTION dbo.fn_FormaCobro;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
/* Jornal de cada puesto con vigencia: un aumento no cambia los dias anteriores. */
CREATE TABLE dbo.JORNAL_PUESTO
(
    COD_PUESTO int NOT NULL CONSTRAINT FK_JORNAL_PUESTO REFERENCES dbo.PUESTO_TRABAJO (COD_PUESTO),
    DESDE      date NOT NULL,
    JORNAL     decimal(18,2) NOT NULL CONSTRAINT CK_JORNAL_PUESTO CHECK (JORNAL > 0),
    CONSTRAINT PK_JORNAL_PUESTO PRIMARY KEY (COD_PUESTO, DESDE)
);
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
INSERT INTO dbo.JORNAL_PUESTO (COD_PUESTO, DESDE, JORNAL) SELECT COD_PUESTO, '20000101', JORNAL FROM dbo.PUESTO_TRABAJO;
ALTER TABLE dbo.PUESTO_TRABAJO DROP CONSTRAINT CK_PUESTO_JORNAL;
ALTER TABLE dbo.PUESTO_TRABAJO DROP COLUMN JORNAL;
ALTER TABLE dbo.PUESTO_TRABAJO ADD CONSTRAINT UQ_PUESTO_NOMBRE UNIQUE (NOMBRE_PUESTO);
ALTER TABLE dbo.CAMPO ADD CONSTRAINT UQ_CAMPO_NOMBRE UNIQUE (NOMBRE);
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
-- La fecha de ingreso no se conocia: se usa la primera jornada del empleado o, si no tiene, la primera de todas
ALTER TABLE dbo.EMPLEADOS ADD
    FECHA_INGRESO date NOT NULL CONSTRAINT DF_EMPLEADOS_INGRESO DEFAULT (GETDATE()),
    FECHA_BAJA date NULL;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
UPDATE e SET FECHA_INGRESO = COALESCE((SELECT MIN(r.FECHA) FROM dbo.REGISTRO r WHERE r.COD_EMPLEADOS = e.COD_EMPLEADOS),
                                      (SELECT MIN(r.FECHA) FROM dbo.REGISTRO r), e.FECHA_INGRESO)
FROM dbo.EMPLEADOS e;
ALTER TABLE dbo.EMPLEADOS ADD CONSTRAINT CK_EMPLEADOS_BAJA CHECK (FECHA_BAJA >= FECHA_INGRESO);
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
ALTER TABLE dbo.EXTRAS ADD
    AJUSTE decimal(18,2) NOT NULL CONSTRAINT DF_EXTRAS_AJUSTE DEFAULT (0),
    DETALLE varchar(100) NULL;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
ALTER TABLE dbo.EXTRAS ADD CONSTRAINT CK_EXTRAS_AJUSTE CHECK (AJUSTE = 0 OR (DETALLE IS NOT NULL AND LEN(DETALLE) > 0));
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
/* Prestamo en cuotas. Cada cuota es una fila de DESCUENTOS en su periodo. */
CREATE TABLE dbo.PRESTAMO
(
    COD_PRESTAMO  int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PRESTAMO PRIMARY KEY,
    COD_EMPLEADOS int NOT NULL CONSTRAINT FK_PRESTAMO_EMPLEADO REFERENCES dbo.EMPLEADOS (COD_EMPLEADOS),
    FECHA         date NOT NULL,
    IMPORTE       decimal(18,2) NOT NULL CONSTRAINT CK_PRESTAMO_IMPORTE CHECK (IMPORTE > 0),
    CUOTAS        tinyint NOT NULL CONSTRAINT CK_PRESTAMO_CUOTAS CHECK (CUOTAS BETWEEN 2 AND 48)
);
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
ALTER TABLE dbo.DESCUENTOS ADD
    COD_PRESTAMO int NULL CONSTRAINT FK_DESCUENTOS_PRESTAMO REFERENCES dbo.PRESTAMO (COD_PRESTAMO),
    CUOTA tinyint NULL;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
ALTER TABLE dbo.DESCUENTOS ADD CONSTRAINT CK_DESC_CUOTA CHECK ((COD_PRESTAMO IS NULL AND CUOTA IS NULL) OR (COD_PRESTAMO IS NOT NULL AND CUOTA IS NOT NULL));
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
/* Liquidacion cerrada: copia de los datos y los importes del momento del cierre.
   Si los descuentos superan lo ganado, TOTAL es 0 y la diferencia queda en SALDO_SIGUIENTE. */
CREATE TABLE dbo.LIQUIDACION
(
    NUMERO                 int NOT NULL CONSTRAINT PK_LIQUIDACION PRIMARY KEY,
    COD_EMPLEADOS          int NOT NULL CONSTRAINT FK_LIQUIDACION_EMPLEADO REFERENCES dbo.EMPLEADOS (COD_EMPLEADOS),
    DESDE                  date NOT NULL,
    HASTA                  date NOT NULL,
    PERIODO                tinyint NOT NULL CONSTRAINT CK_LIQUIDACION_PERIODO CHECK (PERIODO IN (0, 1, 2)),
    ESTADO                 char(1) NOT NULL CONSTRAINT CK_LIQUIDACION_ESTADO CHECK (ESTADO IN ('C', 'P', 'A')),
    FECHA_EMISION          datetime NOT NULL CONSTRAINT DF_LIQUIDACION_EMISION DEFAULT (GETDATE()),
    FECHA_PAGO             date NULL,
    LEGAJO                 int NOT NULL,
    APELLIDO               varchar(80) NOT NULL,
    NOMBRE                 varchar(80) NOT NULL,
    PUESTO                 varchar(80) NOT NULL,
    JORNAL                 varchar(200) NOT NULL,
    DIAS                   decimal(5,1) NOT NULL,
    HORAS_EXTRAS           decimal(7,2) NOT NULL,
    IMPORTE_JORNADAS       decimal(18,2) NOT NULL,
    IMPORTE_HORAS_EXTRAS   decimal(18,2) NOT NULL,
    FALTAS_INJUSTIFICADAS  int NOT NULL,
    PORCENTAJE_PRESENTISMO decimal(5,2) NOT NULL,
    PRESENTISMO            decimal(18,2) NOT NULL,
    EXTRAS                 decimal(18,2) NOT NULL,
    DESCUENTOS             decimal(18,2) NOT NULL,
    SALDO_ANTERIOR         decimal(18,2) NOT NULL,
    TOTAL                  decimal(18,2) NOT NULL,
    SALDO_SIGUIENTE        decimal(18,2) NOT NULL,
    CONSTRAINT CK_LIQUIDACION_FECHAS CHECK (HASTA >= DESDE),
    CONSTRAINT CK_LIQUIDACION_PAGO CHECK ((ESTADO = 'P' AND FECHA_PAGO IS NOT NULL) OR (ESTADO <> 'P' AND FECHA_PAGO IS NULL)),
    CONSTRAINT CK_LIQUIDACION_SALDOS CHECK (SALDO_ANTERIOR >= 0 AND TOTAL >= 0 AND SALDO_SIGUIENTE >= 0 AND (TOTAL = 0 OR SALDO_SIGUIENTE = 0)),
    CONSTRAINT CK_LIQUIDACION_CUENTA CHECK (IMPORTE_JORNADAS + IMPORTE_HORAS_EXTRAS + PRESENTISMO + EXTRAS - DESCUENTOS - SALDO_ANTERIOR
                                            = TOTAL - SALDO_SIGUIENTE)
);
CREATE INDEX IX_LIQUIDACION_EMPLEADO ON dbo.LIQUIDACION (COD_EMPLEADOS, DESDE);
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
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
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
-- Jornal vigente de un puesto en una fecha. Antes de la primera vigencia se usa el primero cargado.
CREATE FUNCTION dbo.fn_Jornal (@COD_PUESTO int, @FECHA date)
RETURNS decimal(18,2)
AS
BEGIN
    RETURN ISNULL((SELECT TOP (1) JORNAL FROM dbo.JORNAL_PUESTO
                   WHERE COD_PUESTO = @COD_PUESTO AND DESDE <= @FECHA ORDER BY DESDE DESC),
                  (SELECT TOP (1) JORNAL FROM dbo.JORNAL_PUESTO
                   WHERE COD_PUESTO = @COD_PUESTO ORDER BY DESDE));
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
-- 1 si el empleado ya tiene una liquidacion cerrada o pagada que incluye esa fecha
CREATE FUNCTION dbo.fn_FechaCerrada (@COD_EMPLEADOS int, @FECHA date)
RETURNS bit
AS
BEGIN
    RETURN CASE WHEN EXISTS (SELECT 1 FROM dbo.LIQUIDACION
                             WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND ESTADO IN ('C', 'P')
                               AND @FECHA BETWEEN DESDE AND HASTA) THEN 1 ELSE 0 END;
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
/* Lo mismo para un extra o un descuento, que se asignan por mes y periodo.
   La liquidacion mensual incluye todo el mes; la 2.a quincena incluye tambien los "Mensual". */
CREATE FUNCTION dbo.fn_PeriodoCerrado (@COD_EMPLEADOS int, @AÑO int, @MES int, @PERIODO tinyint)
RETURNS bit
AS
BEGIN
    RETURN CASE WHEN EXISTS (SELECT 1 FROM dbo.LIQUIDACION
                             WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND ESTADO IN ('C', 'P')
                               AND YEAR(DESDE) = @AÑO AND MONTH(DESDE) = @MES
                               AND (PERIODO = 0 OR PERIODO = @PERIODO OR (PERIODO = 2 AND @PERIODO = 0))) THEN 1 ELSE 0 END;
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

-- Fecha del movimiento mas antiguo, anterior a @ANTES, que no esta en ninguna liquidacion cerrada
CREATE FUNCTION dbo.fn_PrimerPendiente (@COD_EMPLEADOS int, @ANTES date)
RETURNS date
AS
BEGIN
    RETURN (SELECT MIN(DIA)
            FROM (SELECT FECHA AS DIA FROM dbo.REGISTRO
                  WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND FECHA < @ANTES AND dbo.fn_FechaCerrada(COD_EMPLEADOS, FECHA) = 0
                  UNION ALL
                  SELECT CONVERT(date, DATEADD(day, CASE m.PERIODO WHEN 2 THEN 15 ELSE 0 END, DATEADD(month, (a.AÑOS - 1900) * 12 + m.COD_MESES - 1, 0)))
                  FROM (SELECT COD_AÑOS, COD_MESES, PERIODO FROM dbo.EXTRAS WHERE COD_EMPLEADOS = @COD_EMPLEADOS
                        UNION SELECT COD_AÑOS, COD_MESES, PERIODO FROM dbo.DESCUENTOS WHERE COD_EMPLEADOS = @COD_EMPLEADOS) m
                  JOIN dbo.AÑOS a ON a.COD_AÑOS = m.COD_AÑOS
                  WHERE dbo.fn_PeriodoCerrado(@COD_EMPLEADOS, a.AÑOS, m.COD_MESES, m.PERIODO) = 0) p
            WHERE DIA < @ANTES);
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

/* Cambia la forma de cobro. Si el mes actual ya tiene movimientos, el cambio rige desde el
   dia 1 del mes siguiente; si no, desde el dia 1 de este mes.
   @CORREGIR = 1 corrige un error de carga: rige desde este mes y reasigna los extras y
   descuentos del mes. No se puede si el mes ya tiene una liquidacion cerrada. */
CREATE PROCEDURE dbo.usp_CambiarFormaCobro
    @COD_EMPLEADOS int,
    @FORMA_COBRO   char(1),
    @HOY           date = NULL,
    @CORREGIR      bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ultima char(1), @mes date, @desde date, @cerrado bit;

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
    SET @cerrado = CASE WHEN EXISTS (SELECT 1 FROM dbo.LIQUIDACION
                                     WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND ESTADO IN ('C', 'P') AND HASTA >= @mes)
                        THEN 1 ELSE 0 END;

    IF @cerrado = 1
       OR (@CORREGIR = 0 AND
          (EXISTS (SELECT 1 FROM dbo.REGISTRO
                   WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND FECHA >= @mes AND FECHA < DATEADD(month, 1, @mes))
           OR EXISTS (SELECT 1 FROM dbo.EXTRAS x JOIN dbo.AÑOS a ON a.COD_AÑOS = x.COD_AÑOS
                      WHERE x.COD_EMPLEADOS = @COD_EMPLEADOS AND a.AÑOS = YEAR(@mes) AND x.COD_MESES = MONTH(@mes))
           OR EXISTS (SELECT 1 FROM dbo.DESCUENTOS d JOIN dbo.AÑOS a ON a.COD_AÑOS = d.COD_AÑOS
                      WHERE d.COD_EMPLEADOS = @COD_EMPLEADOS AND a.AÑOS = YEAR(@mes) AND d.COD_MESES = MONTH(@mes))))
        SET @desde = DATEADD(month, 1, @mes);

    DELETE FROM dbo.FORMA_COBRO_EMPLEADO WHERE COD_EMPLEADOS = @COD_EMPLEADOS AND DESDE >= @desde;

    IF ISNULL(dbo.fn_FormaCobro(@COD_EMPLEADOS, @desde), '') <> @FORMA_COBRO
        INSERT INTO dbo.FORMA_COBRO_EMPLEADO (COD_EMPLEADOS, DESDE, FORMA_COBRO)
        VALUES (@COD_EMPLEADOS, @desde, @FORMA_COBRO);

    IF @CORREGIR = 1 AND @desde = @mes
    BEGIN
        UPDATE x SET PERIODO = CASE WHEN @FORMA_COBRO = 'M' THEN 0 WHEN DAY(x.FECHA) <= 15 THEN 1 ELSE 2 END
        FROM dbo.EXTRAS x JOIN dbo.AÑOS a ON a.COD_AÑOS = x.COD_AÑOS
        WHERE x.COD_EMPLEADOS = @COD_EMPLEADOS AND a.AÑOS = YEAR(@mes) AND x.COD_MESES = MONTH(@mes);

        UPDATE d SET PERIODO = CASE WHEN @FORMA_COBRO = 'M' THEN 0 WHEN DAY(d.FECHA) <= 15 THEN 1 ELSE 2 END
        FROM dbo.DESCUENTOS d JOIN dbo.AÑOS a ON a.COD_AÑOS = d.COD_AÑOS
        WHERE d.COD_EMPLEADOS = @COD_EMPLEADOS AND a.AÑOS = YEAR(@mes) AND d.COD_MESES = MONTH(@mes);
    END
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

-- Fija el jornal de un puesto desde una fecha. Si ya habia uno con esa fecha, lo corrige.
CREATE PROCEDURE dbo.usp_CambiarJornal
    @COD_PUESTO int,
    @DESDE      date,
    @JORNAL     decimal(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.JORNAL_PUESTO SET JORNAL = @JORNAL WHERE COD_PUESTO = @COD_PUESTO AND DESDE = @DESDE;
    IF @@ROWCOUNT = 0
        INSERT INTO dbo.JORNAL_PUESTO (COD_PUESTO, DESDE, JORNAL) VALUES (@COD_PUESTO, @DESDE, @JORNAL);
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

/* Extras y descuentos:
   - el periodo corresponde a la forma de cobro (quincenal 1 o 2, mensual 0). Se controla al
     cargar o cambiar el periodo, no al corregir un importe;
   - la fecha no puede ser futura;
   - no se toca un periodo ya cerrado. */
CREATE TRIGGER dbo.TR_EXTRAS_PERIODO ON dbo.EXTRAS AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM (SELECT COD_EMPLEADOS, COD_AÑOS, COD_MESES, PERIODO FROM inserted
                     UNION SELECT COD_EMPLEADOS, COD_AÑOS, COD_MESES, PERIODO FROM deleted) t
               JOIN dbo.AÑOS a ON a.COD_AÑOS = t.COD_AÑOS
               WHERE dbo.fn_PeriodoCerrado(t.COD_EMPLEADOS, a.AÑOS, t.COD_MESES, t.PERIODO) = 1)
    BEGIN
        RAISERROR('Ese período ya está cerrado para el empleado. Cargue la corrección como ajuste en el período siguiente.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM inserted WHERE FECHA > CONVERT(date, GETDATE()))
    BEGIN
        RAISERROR('La fecha no puede ser posterior a hoy.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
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
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
CREATE TRIGGER dbo.TR_DESCUENTOS_PERIODO ON dbo.DESCUENTOS AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM (SELECT COD_EMPLEADOS, COD_AÑOS, COD_MESES, PERIODO FROM inserted
                     UNION SELECT COD_EMPLEADOS, COD_AÑOS, COD_MESES, PERIODO FROM deleted) t
               JOIN dbo.AÑOS a ON a.COD_AÑOS = t.COD_AÑOS
               WHERE dbo.fn_PeriodoCerrado(t.COD_EMPLEADOS, a.AÑOS, t.COD_MESES, t.PERIODO) = 1)
    BEGIN
        RAISERROR('Ese período ya está cerrado para el empleado. Elija un período abierto.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM inserted WHERE FECHA > CONVERT(date, GETDATE()))
    BEGIN
        RAISERROR('La fecha no puede ser posterior a hoy.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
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
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

/* Faltas: no se tocan periodos cerrados, una injustificada no puede ser futura y no puede
   coincidir con una jornada completa. Con media jornada si puede haber falta. */
CREATE TRIGGER dbo.TR_AUSENCIAS_REGLAS ON dbo.AUSENCIAS AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM (SELECT COD_EMPLEADOS, FECHA FROM inserted
                              UNION SELECT COD_EMPLEADOS, FECHA FROM deleted) t
               WHERE dbo.fn_FechaCerrada(t.COD_EMPLEADOS, t.FECHA) = 1)
    BEGIN
        RAISERROR('Ese período ya está cerrado para el empleado. No se pueden cambiar sus faltas.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM inserted WHERE JUSTIFICADA = 0 AND FECHA > CONVERT(date, GETDATE()))
    BEGIN
        RAISERROR('Una falta injustificada no puede tener una fecha posterior a hoy.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.REGISTRO r ON r.COD_EMPLEADOS = i.COD_EMPLEADOS AND r.FECHA = i.FECHA
               GROUP BY i.COD_EMPLEADOS, i.FECHA
               HAVING SUM(CASE WHEN r.JORNADA_COMPLETA = 1 THEN 2 ELSE 1 END) >= 2)
    BEGIN
        RAISERROR('El empleado tiene una jornada completa cargada ese día. Corrija la jornada antes de cargar la falta.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

/* Jornadas: no se tocan periodos cerrados ni fechas futuras, el empleado tiene que estar activo
   ese dia y, sumando todos los campos, no se pasa de una jornada y 16 horas extra por dia. */
CREATE TRIGGER dbo.TR_REGISTRO_REGLAS ON dbo.REGISTRO AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM (SELECT COD_EMPLEADOS, FECHA FROM inserted
                              UNION SELECT COD_EMPLEADOS, FECHA FROM deleted) t
               WHERE dbo.fn_FechaCerrada(t.COD_EMPLEADOS, t.FECHA) = 1)
    BEGIN
        RAISERROR('Ese período ya está cerrado para el empleado. No se pueden cambiar sus jornadas.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM inserted WHERE FECHA > CONVERT(date, GETDATE()))
    BEGIN
        RAISERROR('La fecha de la jornada no puede ser posterior a hoy.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.EMPLEADOS e ON e.COD_EMPLEADOS = i.COD_EMPLEADOS
               WHERE i.FECHA < e.FECHA_INGRESO OR i.FECHA > e.FECHA_BAJA)
    BEGIN
        RAISERROR('El empleado no estaba activo en esa fecha. Revise su fecha de ingreso y de baja.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1
               FROM (SELECT DISTINCT COD_EMPLEADOS, FECHA FROM inserted) i
               JOIN dbo.REGISTRO r ON r.COD_EMPLEADOS = i.COD_EMPLEADOS AND r.FECHA = i.FECHA
               GROUP BY i.COD_EMPLEADOS, i.FECHA
               HAVING SUM(CASE WHEN r.JORNADA_COMPLETA = 1 THEN 2 ELSE 1 END) > 2)
    BEGIN
        RAISERROR('El empleado ya tiene la jornada de ese día cubierta. Entre todos los campos se admite una completa o dos medias.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1
               FROM (SELECT DISTINCT COD_EMPLEADOS, FECHA FROM inserted) i
               JOIN dbo.REGISTRO r ON r.COD_EMPLEADOS = i.COD_EMPLEADOS AND r.FECHA = i.FECHA
               GROUP BY i.COD_EMPLEADOS, i.FECHA
               HAVING SUM(r.HORAS_EXTRAS) > 16)
    BEGIN
        RAISERROR('El empleado supera las 16 horas extra en ese día, sumando todos los campos.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    IF EXISTS (SELECT 1
               FROM (SELECT DISTINCT COD_EMPLEADOS, FECHA FROM inserted) i
               JOIN dbo.AUSENCIAS a ON a.COD_EMPLEADOS = i.COD_EMPLEADOS AND a.FECHA = i.FECHA
               JOIN dbo.REGISTRO r ON r.COD_EMPLEADOS = i.COD_EMPLEADOS AND r.FECHA = i.FECHA
               GROUP BY i.COD_EMPLEADOS, i.FECHA
               HAVING SUM(CASE WHEN r.JORNADA_COMPLETA = 1 THEN 2 ELSE 1 END) >= 2)
    BEGIN
        RAISERROR('El empleado tiene una falta cargada ese día. Corrija la falta antes de cargar una jornada completa.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

-- Las fechas de ingreso y de baja no pueden dejar jornadas afuera
CREATE TRIGGER dbo.TR_EMPLEADOS_FECHAS ON dbo.EMPLEADOS AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.REGISTRO r ON r.COD_EMPLEADOS = i.COD_EMPLEADOS
               WHERE r.FECHA < i.FECHA_INGRESO OR r.FECHA > i.FECHA_BAJA)
    BEGIN
        RAISERROR('El empleado tiene jornadas cargadas fuera de esas fechas de ingreso o de baja.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

/* Liquidaciones cerradas: los importes no cambian nunca.
   Estados: C = cerrada, P = pagada, A = anulada. Solo se pasa de C a P o de C a A.
   Se cierran y se anulan en orden, porque el saldo de una pasa a la siguiente. */
CREATE TRIGGER dbo.TR_LIQUIDACION_REGLAS ON dbo.LIQUIDACION AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @error varchar(400);

    IF NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        IF EXISTS (SELECT 1 FROM deleted)
            SET @error = 'Una liquidación no se puede borrar. Si no está pagada, se puede anular.';
    END
    ELSE IF EXISTS (SELECT 1 FROM deleted)
    BEGIN
        IF EXISTS (SELECT NUMERO, COD_EMPLEADOS, DESDE, HASTA, PERIODO, FECHA_EMISION, LEGAJO, APELLIDO, NOMBRE, PUESTO, JORNAL, DIAS,
                          HORAS_EXTRAS, IMPORTE_JORNADAS, IMPORTE_HORAS_EXTRAS, FALTAS_INJUSTIFICADAS, PORCENTAJE_PRESENTISMO,
                          PRESENTISMO, EXTRAS, DESCUENTOS, SALDO_ANTERIOR, TOTAL, SALDO_SIGUIENTE FROM inserted
                   EXCEPT
                   SELECT NUMERO, COD_EMPLEADOS, DESDE, HASTA, PERIODO, FECHA_EMISION, LEGAJO, APELLIDO, NOMBRE, PUESTO, JORNAL, DIAS,
                          HORAS_EXTRAS, IMPORTE_JORNADAS, IMPORTE_HORAS_EXTRAS, FALTAS_INJUSTIFICADAS, PORCENTAJE_PRESENTISMO,
                          PRESENTISMO, EXTRAS, DESCUENTOS, SALDO_ANTERIOR, TOTAL, SALDO_SIGUIENTE FROM deleted)
            SET @error = 'Los importes de una liquidación cerrada no se pueden cambiar.';
        ELSE IF EXISTS (SELECT 1 FROM deleted WHERE ESTADO <> 'C') OR EXISTS (SELECT 1 FROM inserted WHERE ESTADO = 'C')
            SET @error = 'Solo se puede pagar o anular una liquidación cerrada que no esté pagada ni anulada.';
        ELSE IF EXISTS (SELECT 1 FROM inserted i
                        JOIN dbo.LIQUIDACION l ON l.COD_EMPLEADOS = i.COD_EMPLEADOS AND l.ESTADO IN ('C', 'P') AND l.DESDE > i.DESDE
                        WHERE i.ESTADO = 'A')
            SET @error = 'Hay un período posterior cerrado. Anule primero el más reciente.';
    END
    ELSE
    BEGIN
        IF EXISTS (SELECT 1 FROM inserted WHERE ESTADO <> 'C')
            SET @error = 'Una liquidación nueva empieza como cerrada.';
        ELSE IF EXISTS (SELECT 1 FROM inserted i
                        JOIN dbo.LIQUIDACION l ON l.COD_EMPLEADOS = i.COD_EMPLEADOS AND l.ESTADO IN ('C', 'P')
                             AND l.NUMERO <> i.NUMERO AND l.HASTA >= i.DESDE)
            SET @error = 'Ese período, o uno posterior, ya está cerrado para el empleado.';
        ELSE IF EXISTS (SELECT 1 FROM inserted WHERE dbo.fn_PrimerPendiente(COD_EMPLEADOS, DESDE) IS NOT NULL)
            SET @error = 'Hay un período anterior con movimientos sin cerrar. Ciérrelo primero, porque su saldo puede pasar a este.';
        ELSE IF EXISTS (SELECT 1 FROM inserted i
                        WHERE i.SALDO_ANTERIOR <> ISNULL((SELECT TOP (1) l.SALDO_SIGUIENTE FROM dbo.LIQUIDACION l
                                                          WHERE l.COD_EMPLEADOS = i.COD_EMPLEADOS AND l.ESTADO IN ('C', 'P') AND l.DESDE < i.DESDE
                                                          ORDER BY l.DESDE DESC), 0))
            SET @error = 'El saldo anterior no coincide con el del último período cerrado. Vuelva a calcular la liquidación.';
    END

    IF @error IS NOT NULL
    BEGIN
        RAISERROR(@error, 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

/* ---------------------- VISTAS ---------------------- */
CREATE VIEW dbo.Vista_Puestos
AS
SELECT p.COD_PUESTO, p.NOMBRE_PUESTO, dbo.fn_Jornal(p.COD_PUESTO, GETDATE()) AS JORNAL
FROM dbo.PUESTO_TRABAJO p;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
-- LEFT JOIN: un empleado sin campo asignado tambien aparece
CREATE VIEW dbo.Vista_Empleados
AS
SELECT e.COD_EMPLEADOS, e.NOMBRE, e.APELLIDO, e.COD_PUESTO, e.LEGAJO, e.TELEFONO, e.DNI, e.DIRECCION,
       e.FECHA_INGRESO, e.FECHA_BAJA, p.NOMBRE_PUESTO, p.JORNAL,
       i.COD_INTERMEDIO, i.COD_CAMPO, c.NOMBRE AS NOMBRE_CAMPO, c.UBICACION,
       u.FORMA_COBRO, -- la ultima elegida (puede regir desde el mes proximo)
       CASE u.FORMA_COBRO WHEN 'M' THEN 'Mensual' ELSE 'Quincenal' END
         + CASE WHEN u.DESDE > GETDATE() THEN ' desde ' + CONVERT(varchar(10), u.DESDE, 103) ELSE '' END AS FORMA_COBRO_NOMBRE
FROM dbo.EMPLEADOS e
JOIN dbo.Vista_Puestos p ON p.COD_PUESTO = e.COD_PUESTO
LEFT JOIN dbo.INTERMEDIO i ON i.COD_EMPLEADOS = e.COD_EMPLEADOS
LEFT JOIN dbo.CAMPO c ON c.COD_CAMPO = i.COD_CAMPO
OUTER APPLY (SELECT TOP (1) f.FORMA_COBRO, f.DESDE
             FROM dbo.FORMA_COBRO_EMPLEADO f
             WHERE f.COD_EMPLEADOS = e.COD_EMPLEADOS
             ORDER BY f.DESDE DESC) u;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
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
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
CREATE VIEW dbo.Vista_Extras
AS
SELECT x.COD_EXTRAS, x.VIATICO, x.NAFTA, x.PULVERIZADORA, x.AJUSTE, x.DETALLE, x.FECHA, x.COD_EMPLEADOS,
       e.LEGAJO, e.APELLIDO, e.NOMBRE, x.COD_MESES, m.MES, x.COD_AÑOS, a.AÑOS, x.PERIODO,
       CASE x.PERIODO WHEN 1 THEN '1.ª quincena' WHEN 2 THEN '2.ª quincena' ELSE 'Mensual' END AS PERIODO_NOMBRE
FROM dbo.EXTRAS x
JOIN dbo.EMPLEADOS e ON e.COD_EMPLEADOS = x.COD_EMPLEADOS
JOIN dbo.MESES m ON m.COD_MESES = x.COD_MESES
JOIN dbo.AÑOS a ON a.COD_AÑOS = x.COD_AÑOS;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
CREATE VIEW dbo.Vista_Descuentos
AS
SELECT d.COD_DESCUENTOS, d.PRESTAMOS, d.ADELANTOS, d.TRANSFERENCIA, d.FECHA, d.COD_EMPLEADOS,
       e.LEGAJO, e.APELLIDO, e.NOMBRE, d.COD_MESES, m.MES, d.COD_AÑOS, a.AÑOS, d.PERIODO,
       CASE d.PERIODO WHEN 1 THEN '1.ª quincena' WHEN 2 THEN '2.ª quincena' ELSE 'Mensual' END AS PERIODO_NOMBRE,
       d.COD_PRESTAMO, d.CUOTA,
       CONVERT(varchar(3), d.CUOTA) + ' de ' + CONVERT(varchar(3), p.CUOTAS) AS CUOTA_NOMBRE
FROM dbo.DESCUENTOS d
JOIN dbo.EMPLEADOS e ON e.COD_EMPLEADOS = d.COD_EMPLEADOS
JOIN dbo.MESES m ON m.COD_MESES = d.COD_MESES
JOIN dbo.AÑOS a ON a.COD_AÑOS = d.COD_AÑOS
LEFT JOIN dbo.PRESTAMO p ON p.COD_PRESTAMO = d.COD_PRESTAMO;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO
CREATE VIEW dbo.Vista_Ausencias
AS
SELECT f.COD_AUSENCIAS, f.COD_EMPLEADOS, f.FECHA, f.JUSTIFICADA, f.MOTIVO, e.LEGAJO, e.APELLIDO, e.NOMBRE
FROM dbo.AUSENCIAS f
JOIN dbo.EMPLEADOS e ON e.COD_EMPLEADOS = f.COD_EMPLEADOS;
GO
IF @@TRANCOUNT = 0 SET NOEXEC ON;
GO

-- Si algun paso fallo, la transaccion ya no esta abierta o quedo incompleta
IF @@TRANCOUNT = 1 AND OBJECT_ID(N'dbo.Vista_Ausencias') IS NOT NULL AND OBJECT_ID(N'dbo.LIQUIDACION') IS NOT NULL
   AND OBJECT_ID(N'dbo.TR_LIQUIDACION_REGLAS') IS NOT NULL AND OBJECT_ID(N'dbo.Vista_Empleados') IS NOT NULL
BEGIN
    COMMIT TRANSACTION;
    PRINT 'Base actualizada.';
END
ELSE
BEGIN
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    RAISERROR('La actualizacion fallo y no se aplico.', 16, 1);
END
GO
SET NOEXEC OFF;
GO
