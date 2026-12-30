using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;

namespace Agropecuaria.Pruebas
{
    // Pruebas automáticas. Devuelve 0 si pasan todas.
    //   Pruebas.exe           cuentas y lectura de importes, sin base de datos
    //   Pruebas.exe base      además, las reglas de la base (con los datos de ejemplo de agropecuaria.sql)
    //   Pruebas.exe base C:\capturas    además, abre las pantallas y guarda una imagen de cada una
    // Las pruebas con base corren cada una en una transacción que se deshace: no dejan cambios.
    static class Programa
    {
        static int bien, mal;

        [STAThread]
        static int Main(string[] args)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = clsMetodos.Argentina;
            Importes();
            Periodos();
            Cuentas();
            Cuotas();
            Excel();
            if (args.Length > 0 && args[0] == "base") Base();
            if (args.Length > 1) Probar("pantallas", () => Pantallas.Recorrer(args[1]));
            Console.WriteLine();
            Console.WriteLine(bien + " de " + (bien + mal) + " comprobaciones correctas");
            return mal == 0 ? 0 : 1;
        }

        internal static void Igual<T>(string que, T esperado, T obtenido)
        {
            bool ok = EqualityComparer<T>.Default.Equals(esperado, obtenido);
            if (ok) bien++; else mal++;
            Console.WriteLine((ok ? "bien  " : "MAL   ") + que + (ok ? "" : ": esperado " + esperado + ", obtenido " + obtenido));
        }

        #region Sin base de datos
        static void Importe(string texto, decimal? esperado)
        {
            decimal valor;
            bool valido = clsMetodos.InterpretarDecimal(texto, out valor);
            Igual("importe \"" + texto + "\"", esperado, valido ? valor : (decimal?)null);
        }

        static void Importes()
        {
            Importe("1500", 1500m);
            Importe("1.500", 1500m); // la falla original: se guardaba 1,50
            Importe("15.000", 15000m);
            Importe("1.500,50", 1500.50m);
            Importe("1500,5", 1500.5m);
            Importe("1500.50", 1500.50m);
            Importe("1.234.567,89", 1234567.89m);
            Importe("2,5", 2.5m);
            Importe("2.5", 2.5m);
            Importe("-300", -300m);
            Importe("", 0m);
            Importe("0,00", 0m);
            foreach (string dudoso in new[] { "1.50.0", "1,500.50", "15.0000", "1.500.5", "1,234", "abc", "1 500", "$100", "1e5", ",", "9999999999999" })
            {
                Importe(dudoso, null);
            }
            decimal ida;
            clsMetodos.InterpretarDecimal(clsMetodos.Mostrar(1234567.8m), out ida);
            Igual("lo que se muestra se puede volver a leer", 1234567.8m, ida);
            Igual("cambio de jornal de 8.000 a 80.000 avisa", true, clsCalculo.CambioGrande(8000, 80000));
            Igual("cambio de jornal de 8.000 a 9.000 no avisa", false, clsCalculo.CambioGrande(8000, 9000));
        }

        static void Periodos()
        {
            Igual("2.ª quincena de febrero bisiesto", new DateTime(2024, 2, 29), new clsPeriodo(new DateTime(2024, 2, 20), "Q").Hasta);
            Igual("día 15 es 1.ª quincena", clsPeriodo.Primera, new clsPeriodo(new DateTime(2026, 12, 15), "Q").Codigo);
            Igual("día 16 es 2.ª quincena", new DateTime(2026, 12, 16), new clsPeriodo(new DateTime(2026, 12, 16), "Q").Desde);
            Igual("mensual toma todo el mes", new DateTime(2026, 12, 31), new clsPeriodo(new DateTime(2026, 12, 3), "M").Hasta);
        }

        static clsDiaTrabajado Dia(int dia, bool completa, decimal extras, decimal jornal)
        {
            return new clsDiaTrabajado { Fecha = new DateTime(2026, 12, dia), Completa = completa, HorasExtras = extras, Jornal = jornal };
        }

        static void Cuentas()
        {
            var dias = new List<clsDiaTrabajado> { Dia(1, true, 2, 8000), Dia(2, false, 0, 8000) };
            clsCalculo c = clsCalculo.Calcular(dias, 5, 0, 1000, 500, 0);
            Igual("días", 1.5m, c.Dias);
            Igual("jornadas", 12000m, c.ImporteJornadas);
            Igual("horas extra al 50 %", 3000m, c.ImporteHorasExtras);
            Igual("presentismo solo sobre jornadas", 600m, c.Presentismo);
            Igual("total", 16100m, c.Total);
            Igual("una falta injustificada quita el presentismo", 0m, clsCalculo.Calcular(dias, 5, 1, 0, 0, 0).Presentismo);

            c = clsCalculo.Calcular(dias, 0, 0, 0, 20000, 0);
            Igual("si los descuentos superan, no se paga negativo", 0m, c.Total);
            Igual("y la diferencia pasa al período siguiente", 5000m, c.SaldoSiguiente);
            c = clsCalculo.Calcular(dias, 0, 0, 0, 0, 5000);
            Igual("el saldo anterior se descuenta", 10000m, c.Total);
            Igual("y no queda saldo", 0m, c.SaldoSiguiente);

            c = clsCalculo.Calcular(new[] { Dia(1, true, 0, 8000), Dia(2, true, 0, 9000) }, 0, 0, 0, 0, 0);
            Igual("cada día se paga con su jornal", 17000m, c.ImporteJornadas);

            var cargados = new HashSet<DateTime> { new DateTime(2026, 12, 1), new DateTime(2026, 12, 2) };
            var faltan = clsCalculo.DiasSinCargar(new DateTime(2026, 12, 1), new DateTime(2026, 12, 15), new DateTime(2026, 12, 7), cargados);
            Igual("días sin cargar, sin fines de semana ni días futuros", "3,4,7", string.Join(",", faltan.ConvertAll(d => d.Day)));
        }

        static void Cuotas()
        {
            decimal[] cuotas = clsCalculo.Cuotas(10000, 3);
            Igual("cuota", 3333.33m, cuotas[0]);
            Igual("los centavos van en la última", 3333.34m, cuotas[2]);
            Igual("las cuotas suman el préstamo", 10000m, cuotas[0] + cuotas[1] + cuotas[2]);
        }

        static void Excel()
        {
            string archivo = Path.GetTempFileName();
            clsExcel.Guardar(archivo, "Hoja", new[] { "Nombre", "Total" }, new List<object[]> { new object[] { "Año <&> D'Prueba", 1500.5m } });
            using (ZipArchive zip = AbrirZip(archivo))
            {
                System.Xml.XmlDocument xml = new System.Xml.XmlDocument();
                xml.Load(zip.GetEntry("xl/worksheets/sheet1.xml").Open());
                Igual("Excel guarda textos y números", "NombreTotalAño <&> D'Prueba1500.5", xml.DocumentElement.InnerText);
            }
            File.Delete(archivo);
        }

        static ZipArchive AbrirZip(string archivo)
        {
            return new ZipArchive(File.OpenRead(archivo), ZipArchiveMode.Read);
        }
        #endregion

        #region Con base de datos
        // Ejecuta una prueba y deshace todo lo que haya hecho
        static void Probar(string que, Action prueba)
        {
            try
            {
                clsMetodos.EnTransaccion(prueba, false);
            }
            catch (Exception ex)
            {
                mal++;
                Console.WriteLine("MAL   " + que + ": " + ex.Message);
            }
        }

        // La acción tiene que fallar con un mensaje que contenga ese texto
        static void Rechaza(string que, string mensaje, Action accion, Action preparar = null)
        {
            string obtenido = "se aceptó";
            try
            {
                clsMetodos.EnTransaccion(() =>
                {
                    if (preparar != null) preparar();
                    accion();
                }, false);
            }
            catch (SqlException ex) { obtenido = clsMetodos.MensajeDeError(ex); }
            catch (clsAvisoException ex) { obtenido = ex.Message; }
            bool ok = obtenido.Contains(mensaje);
            Igual("rechaza " + que + (ok ? "" : " [" + obtenido + "]"), true, ok);
        }

        static object Valor(string sql, params SqlParameter[] p)
        {
            return clsMetodos.GetSql(sql, p).Rows[0][0];
        }

        internal static clsEmpleado Emp(int legajo)
        {
            return clsEmpleado.DesdeFila(clsMetodos.GetSql("select * from Vista_Empleados where LEGAJO = @l", clsMetodos.Par("@l", legajo)).Rows[0]);
        }

        static int Codigo(int legajo) { return Emp(legajo).COD_EMPLEADOS; }

        static void Jornada(int legajo, string fecha, int campo, bool completa, decimal extras)
        {
            clsMetodos.Ejecutar("insert into REGISTRO (COD_EMPLEADOS, COD_CAMPO, FECHA, JORNADA_COMPLETA, HORAS_EXTRAS) values (@e, @c, @f, @j, @h)",
                clsMetodos.Par("@e", Codigo(legajo)), clsMetodos.Par("@c", campo), clsMetodos.Par("@f", DateTime.Parse(fecha)),
                clsMetodos.Par("@j", completa), clsMetodos.Par("@h", extras));
        }

        static clsAdelantos Descuento(int legajo, string fecha, int periodo, decimal prestamo, decimal adelanto)
        {
            DateTime f = DateTime.Parse(fecha);
            return new clsAdelantos
            {
                COD_EMPLEADOS = Codigo(legajo),
                FECHA = f,
                COD_MESES = f.Month,
                PERIODO = periodo,
                COD_AÑOS = clsMetodos.Entero(Valor("select COD_AÑOS from AÑOS where AÑOS = @a", clsMetodos.Par("@a", f.Year))),
                PRESTAMOS = prestamo,
                ADELANTOS = adelanto
            };
        }

        internal static int Cerrar(int legajo, string fecha) { return clsLiquidacion.Cerrar(Emp(legajo), DateTime.Parse(fecha)); }
        static clsLiquidacion Liq(int legajo, string fecha) { return new clsLiquidacion(Emp(legajo), DateTime.Parse(fecha)); }

        static void Base()
        {
            Probar("liquidación de ejemplo", () =>
            {
                Igual("1001, 2.ª quincena de diciembre", 88400m, Liq(1001, "20/12/2026").Cuenta.Total);
                Igual("1002, 1.ª quincena: sin presentismo", 0m, Liq(1002, "10/12/2026").Cuenta.Presentismo);
                Igual("1004 cobra por mes", clsPeriodo.Mensual, Liq(1004, "10/12/2026").Periodo.Codigo);
            });

            // Jornadas
            Rechaza("dos jornadas completas el mismo día en campos distintos", "ya tiene la jornada", () => Jornada(1001, "02/11/2026", 1, true, 0));
            Rechaza("más de 16 horas extra en un día", "16 horas", () => { Jornada(1006, "02/11/2026", 1, false, 9); Jornada(1006, "02/11/2026", 2, false, 9); });
            Rechaza("una jornada futura", "posterior a hoy", () => Jornada(1006, DateTime.Today.AddDays(1).ToString("dd/MM/yyyy"), 1, true, 0));
            Rechaza("una jornada anterior al ingreso", "no estaba activo", () => Jornada(1006, "30/10/2026", 1, true, 0));
            Rechaza("una jornada completa con falta", "falta cargada", () => Jornada(1002, "03/12/2026", 1, true, 0));
            Probar("dos medias", () =>
            {
                Jornada(1006, "02/11/2026", 1, false, 0);
                Jornada(1006, "02/11/2026", 2, false, 0);
                Igual("dos medias en campos distintos suman un día", 1m, Liq(1006, "02/11/2026").Cuenta.Dias);
            });
            Rechaza("un puesto repetido", "Ya existe", () => clsMetodos.Ejecutar("insert into PUESTO_TRABAJO (NOMBRE_PUESTO) values ('Encargado')"));
            Rechaza("un adelanto con fecha futura", "posterior a hoy", () =>
            {
                clsMetodos.AsegurarAño(DateTime.Today.Year + 1);
                Descuento(1001, "01/01/" + (DateTime.Today.Year + 1), 1, 0, 100).Guardar();
            });

            // Jornal con vigencia
            Probar("vigencia del jornal", () =>
            {
                decimal noviembre = Liq(1001, "20/11/2026").Cuenta.Total;
                clsMetodos.Ejecutar("exec usp_CambiarJornal @p, '20261217', 16000", clsMetodos.Par("@p", Emp(1001).COD_PUESTO));
                Igual("un aumento no cambia los períodos anteriores", noviembre, Liq(1001, "20/11/2026").Cuenta.Total);
                clsLiquidacion liq = Liq(1001, "20/12/2026");
                Igual("cambia desde su fecha", true, liq.Cuenta.ImporteJornadas > 88000m);
                Igual("el comprobante muestra los dos jornales", "8.000,00; desde el 17/12, 16.000,00", liq.Jornal);
            });

            // Cierre
            Probar("cierre", () =>
            {
                decimal total = Liq(1001, "10/11/2026").Cuenta.Total;
                int numero = Cerrar(1001, "10/11/2026");
                clsMetodos.Ejecutar("update JORNAL_PUESTO set JORNAL = JORNAL * 2");
                clsMetodos.Ejecutar("update EMPLEADOS set COD_PUESTO = (select max(COD_PUESTO) from PUESTO_TRABAJO) where LEGAJO = 1001");
                clsLiquidacion liq = Liq(1001, "10/11/2026");
                Igual("cambiar el jornal y el puesto no cambia lo cerrado", total, liq.Cuenta.Total);
                Igual("conserva el puesto del cierre", "Peón general", liq.Puesto);
                Igual("conserva el jornal del cierre", "8.000,00", liq.Jornal);
                Igual("los números son correlativos", numero + 1, Cerrar(1002, "10/11/2026"));
                clsLiquidacion.Anular(numero + 1);
                Igual("un número anulado no se vuelve a usar", numero + 2, Cerrar(1002, "10/11/2026"));
            });
            Action cerrar = () => Cerrar(1001, "10/11/2026");
            Rechaza("cerrar dos veces", "ya está cerrado", () => Cerrar(1001, "10/11/2026"), cerrar);
            Rechaza("cerrar salteando un período", "período anterior", () => Cerrar(1001, "20/11/2026"));
            Rechaza("cerrar un período vacío", "No hay movimientos", () => Cerrar(1006, "20/11/2026"));
            Rechaza("cambiar una jornada de un período cerrado", "ya está cerrado", () => clsMetodos.Ejecutar("update REGISTRO set HORAS_EXTRAS = 1 where FECHA = '20261103'"), cerrar);
            Rechaza("borrar una jornada de un período cerrado", "ya está cerrado", () => clsMetodos.Ejecutar("delete from REGISTRO where FECHA = '20261103'"), cerrar);
            Rechaza("mover una jornada fuera de un período cerrado", "ya está cerrado",
                () => clsMetodos.Ejecutar("update REGISTRO set FECHA = '20261121' where FECHA = '20261103' and COD_EMPLEADOS = @e", clsMetodos.Par("@e", Codigo(1001))), cerrar);
            Rechaza("cargar una falta en un período cerrado", "ya está cerrado",
                () => clsMetodos.Ejecutar("insert into AUSENCIAS (COD_EMPLEADOS, FECHA, JUSTIFICADA) values (@e, '20261101', 1)", clsMetodos.Par("@e", Codigo(1001))), cerrar);
            Rechaza("cargar un adelanto en un período cerrado", "ya está cerrado", () => Descuento(1001, "05/11/2026", 1, 0, 100).Guardar(), cerrar);
            Rechaza("cambiar un importe cerrado", "no se pueden cambiar", () => clsMetodos.Ejecutar("update LIQUIDACION set PUESTO = 'Otro'"), cerrar);
            Rechaza("borrar una liquidación", "no se puede borrar", () => clsMetodos.Ejecutar("delete from LIQUIDACION"), cerrar);
            Rechaza("anular una pagada", "Solo se puede", () => clsLiquidacion.Anular(clsMetodos.Entero(Valor("select max(NUMERO) from LIQUIDACION"))),
                () => clsLiquidacion.Pagar(Cerrar(1001, "10/11/2026"), DateTime.Today));
            Rechaza("anular fuera de orden", "período posterior", () => clsLiquidacion.Anular(clsMetodos.Entero(Valor("select min(NUMERO) from LIQUIDACION where ESTADO = 'C'"))),
                () => { Cerrar(1001, "10/11/2026"); Cerrar(1001, "20/11/2026"); });
            Rechaza("cerrar si los datos cambiaron después de verlos", "Los datos cambiaron", () =>
            {
                clsLiquidacion vista = Liq(1001, "10/11/2026");
                Descuento(1001, "05/11/2026", 1, 0, 100).Guardar();
                clsLiquidacion.Cerrar(Emp(1001), new DateTime(2026, 11, 10), vista);
            });
            Probar("anulación", () =>
            {
                clsLiquidacion.Anular(Cerrar(1001, "10/11/2026"));
                Descuento(1001, "05/11/2026", 1, 0, 100).Guardar();
                Igual("al anular, el período se puede corregir", false, Liq(1001, "10/11/2026").Cerrada);
            });

            // Saldo que pasa al período siguiente
            Probar("saldo", () =>
            {
                decimal ganado = Liq(1001, "10/11/2026").Cuenta.Total;
                decimal segunda = Liq(1001, "20/11/2026").Cuenta.Total;
                Descuento(1001, "05/11/2026", 1, 0, ganado + 30000).Guardar();
                Cerrar(1001, "10/11/2026");
                Igual("si el adelanto supera el sueldo, cobra 0", 0m, Liq(1001, "10/11/2026").Cuenta.Total);
                Igual("la diferencia se descuenta en el período siguiente", segunda - 30000, Liq(1001, "20/11/2026").Cuenta.Total);
                Cerrar(1001, "20/11/2026");
                Igual("y no se descuenta de nuevo en el otro", 0m, Liq(1001, "10/12/2026").Cuenta.SaldoAnterior);
            });
            Probar("saldo grande", () =>
            {
                Descuento(1001, "05/11/2026", 1, 0, 1000000).Guardar();
                Cerrar(1001, "10/11/2026");
                Cerrar(1001, "20/11/2026");
                clsLiquidacion liq = Liq(1001, "20/11/2026");
                Igual("un saldo grande se arrastra más de un período", liq.Cuenta.SaldoSiguiente, Liq(1001, "10/12/2026").Cuenta.SaldoAnterior);
                Igual("y sigue siendo mayor que cero", true, liq.Cuenta.SaldoSiguiente > 0);
            });
            // Ajustes
            Probar("ajuste", () =>
            {
                decimal antes = Liq(1001, "20/12/2026").Cuenta.Total;
                clsAdelantos d = Descuento(1001, "21/12/2026", 2, 0, 0);
                new clsExtras { COD_EMPLEADOS = d.COD_EMPLEADOS, COD_AÑOS = d.COD_AÑOS, COD_MESES = 12, PERIODO = 2, FECHA = d.FECHA, AJUSTE = -400, DETALLE = "Corrección de noviembre" }.Guardar();
                Igual("un ajuste puede restar", antes - 400, Liq(1001, "20/12/2026").Cuenta.Total);
            });

            // Préstamos en cuotas
            Probar("cuotas", () =>
            {
                clsAdelantos p = Descuento(1001, "20/12/2026", 2, 10000, 0);
                p.AltaEnCuotas(4);
                DataTable t = clsMetodos.GetSql("select AÑOS, COD_MESES, PERIODO, PRESTAMOS, CUOTA_NOMBRE from Vista_Descuentos where COD_PRESTAMO = @p order by CUOTA", clsMetodos.Par("@p", p.COD_PRESTAMO));
                Igual("una cuota por quincena, y pasa de año", "2026/12/2 2027/1/1 2027/1/2 2027/2/1", string.Join(" ", new List<DataRow>(t.Select()).ConvertAll(r => r[0] + "/" + r[1] + "/" + r[2])));
                Igual("número de cuota", "4 de 4", Convert.ToString(t.Rows[3]["CUOTA_NOMBRE"]));
                p.Borrar(false);
                Igual("al borrar una, el préstamo baja", 7500m, clsMetodos.Importe(Valor("select IMPORTE from PRESTAMO where COD_PRESTAMO = @p", clsMetodos.Par("@p", p.COD_PRESTAMO))));
                p.Borrar(true);
                Igual("al borrar todas, desaparece", 0, clsMetodos.Entero(Valor("select count(*) from PRESTAMO where COD_PRESTAMO = @p", clsMetodos.Par("@p", p.COD_PRESTAMO))));
            });
            Probar("cuotas de un mensual", () =>
            {
                clsAdelantos p = Descuento(1004, "20/12/2026", 0, 3000, 0);
                p.AltaEnCuotas(3);
                Igual("una cuota por mes", 2, clsMetodos.Entero(Valor("select COD_MESES from DESCUENTOS where COD_PRESTAMO = @p and CUOTA = 3", clsMetodos.Par("@p", p.COD_PRESTAMO))));
            });

            // Bajas y forma de cobro
            Rechaza("una baja anterior a la última jornada", "jornadas cargadas fuera", () => { clsEmpleado emp = Emp(1001); emp.FECHA_BAJA = new DateTime(2026, 12, 1); emp.Modificar(); });
            Rechaza("una jornada posterior a la baja", "no estaba activo", () => Jornada(1006, "10/11/2026", 1, true, 0),
                () => { clsEmpleado emp = Emp(1006); emp.FECHA_BAJA = new DateTime(2026, 11, 5); emp.Modificar(); });
            Probar("cambio de la forma de cobro", () =>
            {
                int emp = Codigo(1001);
                clsMetodos.Ejecutar("exec usp_CambiarFormaCobro @e, 'M', '20261220', 0", clsMetodos.Par("@e", emp));
                Igual("un cambio normal rige desde el mes próximo", "Q", clsPeriodo.FormaCobro(emp, 2026, 12));
            });
            Probar("corrección de la forma de cobro", () =>
            {
                int emp = Codigo(1001);
                decimal quincenas = Liq(1001, "10/12/2026").Cuenta.Total + Liq(1001, "20/12/2026").Cuenta.Total;
                clsMetodos.Ejecutar("exec usp_CambiarFormaCobro @e, 'M', '20261220', 1", clsMetodos.Par("@e", emp));
                Igual("una corrección rige desde este mes", "M", clsPeriodo.FormaCobro(emp, 2026, 12));
                Igual("y el total del mes es la suma de las quincenas", quincenas, Liq(1001, "20/12/2026").Cuenta.Total);
            });

            // Planilla diaria
            DateTime dia = new DateTime(2026, 11, 10);
            Probar("planilla", () =>
            {
                DataTable t = clsPlanilla.Cargar(dia, 1, true);
                Igual("con todos, lista a los 6 empleados", 6, t.Rows.Count);
                DataRow fabian = t.Select("LEGAJO = 1006")[0];
                fabian["JORNADA"] = clsPlanilla.Media;
                fabian["HORAS"] = 1.5m;
                Igual("guarda solo lo que cambió", 1, clsPlanilla.Guardar(dia, 1, t));
                Igual("guarda la jornada", 0.5m, Liq(1006, "10/11/2026").Cuenta.Dias);
                foreach (string estado in new[] { clsPlanilla.MediaFaltaInjustificada, clsPlanilla.FaltaInjustificada, clsPlanilla.Completa, clsPlanilla.FaltaJustificada, clsPlanilla.MediaFaltaJustificada, clsPlanilla.SinCargar })
                {
                    t = clsPlanilla.Cargar(dia, 1, true);
                    fabian = t.Select("LEGAJO = 1006")[0];
                    fabian["JORNADA"] = estado;
                    fabian["HORAS"] = 0m;
                    clsPlanilla.Guardar(dia, 1, t);
                    Igual("planilla: pasa a \"" + estado + "\"", estado, Convert.ToString(clsPlanilla.Cargar(dia, 1, true).Select("LEGAJO = 1006")[0]["JORNADA"]));
                }
            });
            Rechaza("horas extra sin jornada en la planilla", "elija una jornada", () =>
            {
                DataTable t = clsPlanilla.Cargar(dia, 1, true);
                t.Select("LEGAJO = 1006")[0]["HORAS"] = 2m;
                clsPlanilla.Guardar(dia, 1, t);
            });
            Rechaza("un motivo sin falta en la planilla", "no eligió una falta", () =>
            {
                DataTable t = clsPlanilla.Cargar(dia, 1, true);
                t.Select("LEGAJO = 1006")[0]["MOTIVO"] = "Trámite";
                clsPlanilla.Guardar(dia, 1, t);
            });
            Rechaza("en la planilla, una segunda jornada en otro campo, y dice de quién es", "Ejemplo, Ana", () =>
            {
                int otro = Emp(1001).COD_CAMPO == 1 ? 2 : 1;
                DataTable t = clsPlanilla.Cargar(dia, otro, true);
                t.Select("LEGAJO = 1001")[0]["JORNADA"] = clsPlanilla.Completa;
                clsPlanilla.Guardar(dia, otro, t);
            });
        }
        #endregion
    }
}
