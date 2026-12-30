using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace Agropecuaria
{
    // Escribe una tabla en un archivo .xlsx. No necesita tener Excel instalado.
    // Los números van como números, así se pueden sumar y filtrar en Excel.
    static class clsExcel
    {
        public static void Guardar(string archivo, string hoja, string[] titulos, List<object[]> filas)
        {
            StringBuilder datos = new StringBuilder();
            AgregarFila(datos, 1, titulos, 1);
            for (int i = 0; i < filas.Count; i++)
            {
                AgregarFila(datos, i + 2, filas[i], 0);
            }

            const string cabecera = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>";
            const string principal = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            const string relaciones = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
            const string paquete = "http://schemas.openxmlformats.org/package/2006/";
            const string tipo = "application/vnd.openxmlformats-officedocument.spreadsheetml.";

            using (FileStream salida = new FileStream(archivo, FileMode.Create))
            using (ZipArchive zip = new ZipArchive(salida, ZipArchiveMode.Create))
            {
                Parte(zip, "[Content_Types].xml", cabecera + "<Types xmlns=\"" + paquete + "content-types\">"
                    + "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>"
                    + "<Default Extension=\"xml\" ContentType=\"application/xml\"/>"
                    + "<Override PartName=\"/xl/workbook.xml\" ContentType=\"" + tipo + "sheet.main+xml\"/>"
                    + "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"" + tipo + "worksheet+xml\"/>"
                    + "<Override PartName=\"/xl/styles.xml\" ContentType=\"" + tipo + "styles+xml\"/></Types>");
                Parte(zip, "_rels/.rels", cabecera + "<Relationships xmlns=\"" + paquete + "relationships\">"
                    + "<Relationship Id=\"rId1\" Type=\"" + relaciones + "/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
                Parte(zip, "xl/workbook.xml", cabecera + "<workbook xmlns=\"" + principal + "\" xmlns:r=\"" + relaciones + "\">"
                    + "<sheets><sheet name=\"" + SecurityElement.Escape(hoja) + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                Parte(zip, "xl/_rels/workbook.xml.rels", cabecera + "<Relationships xmlns=\"" + paquete + "relationships\">"
                    + "<Relationship Id=\"rId1\" Type=\"" + relaciones + "/worksheet\" Target=\"worksheets/sheet1.xml\"/>"
                    + "<Relationship Id=\"rId2\" Type=\"" + relaciones + "/styles\" Target=\"styles.xml\"/></Relationships>");
                // Estilos: 0 = normal, 1 = negrita, 2 = importe con miles
                Parte(zip, "xl/styles.xml", cabecera + "<styleSheet xmlns=\"" + principal + "\">"
                    + "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>"
                    + "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill></fills>"
                    + "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>"
                    + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>"
                    + "<cellXfs count=\"3\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>"
                    + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>"
                    + "<xf numFmtId=\"4\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/></cellXfs></styleSheet>");
                Parte(zip, "xl/worksheets/sheet1.xml", cabecera + "<worksheet xmlns=\"" + principal + "\">"
                    + "<cols><col min=\"1\" max=\"" + titulos.Length + "\" width=\"17\" customWidth=\"1\"/></cols>"
                    + "<sheetData>" + datos + "</sheetData></worksheet>");
            }
        }

        private static void AgregarFila(StringBuilder xml, int numero, object[] valores, int estiloTexto)
        {
            xml.Append("<row r=\"" + numero + "\">");
            foreach (object valor in valores)
            {
                if (valor is decimal)
                {
                    xml.Append("<c s=\"2\"><v>" + ((decimal)valor).ToString(CultureInfo.InvariantCulture) + "</v></c>");
                }
                else if (valor is int)
                {
                    xml.Append("<c><v>" + valor + "</v></c>");
                }
                else
                {
                    xml.Append("<c s=\"" + estiloTexto + "\" t=\"inlineStr\"><is><t>" + SecurityElement.Escape(Convert.ToString(valor)) + "</t></is></c>");
                }
            }
            xml.Append("</row>");
        }

        private static void Parte(ZipArchive zip, string nombre, string contenido)
        {
            using (StreamWriter escritor = new StreamWriter(zip.CreateEntry(nombre).Open(), new UTF8Encoding(false)))
            {
                escritor.Write(contenido);
            }
        }
    }
}
