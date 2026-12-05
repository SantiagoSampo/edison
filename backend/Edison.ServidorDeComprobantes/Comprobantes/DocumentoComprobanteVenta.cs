using System.Globalization;
using Edison.Eventos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Edison.ServidorDeComprobantes.Comprobantes;

public sealed class DocumentoComprobanteVenta(VentaRegistradaEvento venta) : IDocument
{
    private static readonly CultureInfo Moneda = CultureInfo.GetCultureInfo("en-US");
    private static readonly Image Logo = CargarRecurso("logo.png");
    private static readonly Image MarcaDeAgua = CargarRecurso("watermark.png");

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(pagina =>
        {
            pagina.Margin(50);
            pagina.Background().Element(ComponerMarcaDeAgua);
            pagina.Header().Element(ComponerEncabezado);
            pagina.Content().PaddingVertical(30).Element(ComponerContenido);
            pagina.Footer().AlignCenter().Text($"Edison · Comprobante de la venta {venta.IdVenta}").FontSize(8);
        });
    }

    private static void ComponerMarcaDeAgua(IContainer contenedor)
    {
        contenedor.AlignCenter().AlignMiddle().Width(350).Image(MarcaDeAgua);
    }

    private void ComponerEncabezado(IContainer contenedor)
    {
        contenedor.Row(fila =>
        {
            fila.RelativeItem().Column(columna =>
            {
                columna.Item().Text("COMPROBANTE DE VENTA").FontSize(22).Bold();
                columna.Item().Text(texto =>
                {
                    texto.Span("Fecha: ").SemiBold();
                    texto.Span($"{venta.FechaVentaUtc.ToLocalTime():dd/MM/yyyy HH:mm}");
                });
            });

            fila.ConstantItem(90).Height(65).AlignRight().Image(Logo).FitArea();
        });
    }

    private void ComponerContenido(IContainer contenedor)
    {
        contenedor.Column(columna =>
        {
            columna.Spacing(20);

            columna.Item().Element(ComponerDatos);

            columna.Item()
                .AlignRight()
                .Text($"Total: {venta.Importe.ToString("C", Moneda)}")
                .FontSize(16)
                .Bold();
        });
    }

    private void ComponerDatos(IContainer contenedor)
    {
        contenedor.Table(tabla =>
        {
            tabla.ColumnsDefinition(columnas =>
            {
                columnas.ConstantColumn(130);
                columnas.RelativeColumn();
            });

            Fila(tabla, "Vehículo", venta.Modelo);
            Fila(tabla, "Descripción", venta.DescripcionModelo);
            Fila(tabla, "Comprador", venta.Comprador);
            Fila(tabla, "Unidades", venta.Cantidad.ToString(CultureInfo.InvariantCulture));
            Fila(tabla, "Precio unitario", venta.PrecioUnitario.ToString("C", Moneda));
            Fila(tabla, "Importe", venta.Importe.ToString("C", Moneda));
            Fila(tabla, "Id de venta", venta.IdVenta);
            Fila(tabla, "Id de reserva", venta.IdReserva);
            Fila(tabla, "Id de pago", venta.IdPago);
        });
    }

    private static void Fila(TableDescriptor tabla, string etiqueta, string valor)
    {
        tabla.Cell().Element(Celda).Text(etiqueta).SemiBold();
        tabla.Cell().Element(Celda).Text(valor);

        static IContainer Celda(IContainer celda) =>
            celda.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6);
    }

    private static Image CargarRecurso(string archivo)
    {
        string nombre = $"Edison.ServidorDeComprobantes.Recursos.{archivo}";

        using Stream recurso = typeof(DocumentoComprobanteVenta).Assembly.GetManifestResourceStream(nombre)
                               ?? throw new FileNotFoundException($"No se encontró el recurso {nombre}.");
        using MemoryStream memoria = new();
        recurso.CopyTo(memoria);

        return Image.FromBinaryData(memoria.ToArray());
    }
}
