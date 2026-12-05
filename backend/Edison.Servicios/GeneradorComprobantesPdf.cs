using System.Globalization;
using Edison.Comun;
using Edison.Dominio;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Edison.Servicios;

public class GeneradorComprobantesPdf : IDocument
{
    private static readonly Image Logo = CargarRecurso("logo.png");
    private static readonly Image MarcaDeAgua = CargarRecurso("watermark.png");

    private readonly Reserva _reserva;
    private readonly Image? _imagenModelo;

    public GeneradorComprobantesPdf(Reserva reserva, byte[]? imagenModelo)
    {
        _reserva = reserva;
        _imagenModelo = CargarImagenModelo(imagenModelo);
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(50);

            page.Background().Element(ComponerMarcaDeAgua);
            page.Header().Element(ComponerEncabezado);
            page.Content().Element(ComponerContenido);

            page.Footer().AlignCenter().Text(text =>
            {
                text.CurrentPageNumber();
                text.Span(" / ");
                text.TotalPages();
            });
        });
    }

    private void ComponerMarcaDeAgua(IContainer container)
    {
        container
            .AlignCenter()
            .AlignMiddle()
            .Width(350)
            .Image(MarcaDeAgua);
    }

    private void ComponerEncabezado(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item()
                    .Text("COMPROBANTE DE RESERVA")
                    .FontSize(22)
                    .Black()
                    .Bold();

                column.Item().Text(text =>
                {
                    text.Span("Id de reserva: ").SemiBold();
                    text.Span(_reserva.Id);
                });

                column.Item().Text(text =>
                {
                    text.Span("Fecha: ").SemiBold();
                    text.Span(
                        $"{_reserva.FechaYHoraUltimaActualizacion.ToLocalTime():dd/MM/yyyy}");
                });
            });

            row.ConstantItem(90)
                .Height(65)
                .AlignRight()
                .Image(Logo)
                .FitArea();
        });
    }

    private void ComponerContenido(IContainer container)
    {
        container.PaddingVertical(30).Column(column =>
        {
            column.Spacing(25);

            column.Item().Element(ComponerTabla);

            decimal precio = (decimal)_reserva.PrecioUnitario;
            decimal total = precio * _reserva.Cantidad;

            column.Item()
                .PaddingRight(8)
                .AlignRight()
                .Text(
                    $"Total: {total.ToString("C", CultureInfo.GetCultureInfo("en-US"))}")
                .Bold()
                .FontSize(16);
        });
    }

    private void ComponerTabla(IContainer container)
    {
        const float margenCelda = 8f;
        const float tamanoEncabezado = 9.5f;
        const float tamanoTexto = 9.5f;
        const float tamanoDescripcion = 9f;
        const float anchoImagen = 80f;

        Modelo modelo = _reserva.Reservado;
        CultureInfo cultura = CultureInfo.GetCultureInfo("en-US");

        decimal precioUnitario = _reserva.PrecioUnitario;
        decimal precioTotal = precioUnitario * _reserva.Cantidad;

        string precio = precioUnitario.ToString("C", cultura);
        string cantidad = _reserva.Cantidad.ToString();
        string total = precioTotal.ToString("C", cultura);

        float anchoModelo = Math.Clamp(
            Math.Max(
                anchoImagen,
                EstimarAnchoTexto(modelo.Nombre, tamanoTexto, negrita: true))
            + margenCelda * 2,
            108f,
            132f);

        float anchoPrecio = CalcularAnchoColumna(
            "Precio Unitario",
            tamanoEncabezado,
            tamanoTexto,
            margenCelda,
            precio);

        float anchoCantidad = CalcularAnchoColumna(
            "Unidades",
            tamanoEncabezado,
            tamanoTexto,
            margenCelda,
            cantidad);

        float anchoTotal = CalcularAnchoColumna(
            "Total",
            tamanoEncabezado,
            tamanoTexto,
            margenCelda,
            total);

        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(anchoModelo);
                columns.RelativeColumn();
                columns.ConstantColumn(anchoPrecio);
                columns.ConstantColumn(anchoCantidad);
                columns.ConstantColumn(anchoTotal);
            });

            table.Header(header =>
            {
                header.Cell().Element(EstiloEncabezado).Text("Modelo");
                header.Cell().Element(EstiloEncabezado).Text("Descripción");
                header.Cell().Element(EstiloEncabezado)
                    .AlignRight().Text("Precio Unitario");
                header.Cell().Element(EstiloEncabezado)
                    .AlignRight().Text("Unidades");
                header.Cell().Element(EstiloEncabezado)
                    .AlignRight().Text("Total");
            });

            table.Cell().Element(EstiloCelda).Column(column =>
            {
                if (_imagenModelo != null)
                {
                    column.Item()
                        .Width(anchoImagen)
                        .Image(_imagenModelo)
                        .FitArea();
                }
                else
                {
                    column.Item()
                        .Text("Este modelo no tiene imagen asignada")
                        .FontSize(8);
                }

                column.Item()
                    .PaddingTop(5)
                    .Text(modelo.Nombre)
                    .FontSize(tamanoTexto);
            });

            table.Cell().Element(EstiloCelda)
                .Text(modelo.Descripcion)
                .FontSize(tamanoDescripcion);

            table.Cell().Element(EstiloCelda)
                .AlignRight()
                .Text(precio)
                .FontSize(tamanoTexto);

            table.Cell().Element(EstiloCelda)
                .AlignRight()
                .Text(cantidad)
                .FontSize(tamanoTexto);

            table.Cell().Element(EstiloCelda)
                .AlignRight()
                .Text(total)
                .FontSize(tamanoTexto);
        });

        IContainer EstiloEncabezado(IContainer celda)
        {
            return celda
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten1)
                .PaddingVertical(6)
                .PaddingHorizontal(margenCelda)
                .DefaultTextStyle(
                    TextStyle.Default.Bold().FontSize(tamanoEncabezado));
        }

        IContainer EstiloCelda(IContainer celda)
        {
            return celda
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .PaddingVertical(8)
                .PaddingHorizontal(margenCelda);
        }
    }

    private static Image CargarRecurso(string archivo)
    {
        string nombre = $"Edison.Servicios.Recursos.{archivo}";

        using Stream recurso =
            typeof(GeneradorComprobantesPdf)
                .Assembly
                .GetManifestResourceStream(nombre)
            ?? throw new FileNotFoundException(
                $"No se encontró el recurso {nombre}.");

        using MemoryStream memoria = new();
        recurso.CopyTo(memoria);

        return Image.FromBinaryData(memoria.ToArray());
    }

    private Image? CargarImagenModelo(byte[]? bytes)
    {
        if (bytes is null)
        {
            return null;
        }

        try
        {
            return Image.FromBinaryData(bytes);
        }
        catch (Exception e)
        {
            Consola.Error($"El comprobante de la reserva {_reserva.Id} se genera sin foto: {e.Message}");
            return null;
        }
    }

    private static float EstimarAnchoTexto(
        string texto,
        float tamano,
        bool negrita = false)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return 0;
        }

        float ancho = 0;

        foreach (char caracter in texto)
        {
            ancho += caracter switch
            {
                ' ' => 0.26f,
                >= '0' and <= '9' => 0.62f,
                >= 'A' and <= 'Z' => 0.65f,
                >= 'a' and <= 'z' => 0.52f,
                'Á' or 'É' or 'Í' or 'Ó' or 'Ú' or 'Ñ' => 0.65f,
                'á' or 'é' or 'í' or 'ó' or 'ú' or 'ñ' => 0.52f,
                '$' => 0.55f,
                ',' or '.' or ':' or ';' or '\'' or '|' => 0.32f,
                _ => 0.45f
            };
        }

        return ancho * tamano * (negrita ? 1.06f : 1f);
    }

    private static float CalcularAnchoColumna(
        string encabezado,
        float tamanoEncabezado,
        float tamanoTexto,
        float margenCelda,
        params string[] valores)
    {
        float ancho = EstimarAnchoTexto(
            encabezado,
            tamanoEncabezado,
            negrita: true);

        foreach (string valor in valores)
        {
            ancho = Math.Max(
                ancho,
                EstimarAnchoTexto(valor, tamanoTexto));
        }

        return Math.Min(ancho + margenCelda * 2 + 4, 100f);
    }
}
