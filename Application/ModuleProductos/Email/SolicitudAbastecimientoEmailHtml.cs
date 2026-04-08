using System.Globalization;
using System.Net;

namespace Application.ModuleProductos.Email;

public static class SolicitudAbastecimientoEmailHtml
{
    public static string Build(SolicitudAbastecimientoEmailContent c)
    {
        string E(string? v) => WebUtility.HtmlEncode(v ?? "");
        string Cell(string label, string value, bool last = false) =>
            $@"<tr><td style=""padding:10px 12px;border-bottom:{(last ? "none" : "1px solid #e2e8f0")};color:#64748b;font-size:11px;text-transform:uppercase;letter-spacing:0.12em;font-weight:600;width:38%;vertical-align:top;"">{label}</td><td style=""padding:10px 12px;border-bottom:{(last ? "none" : "1px solid #e2e8f0")};font-size:14px;color:#0f172a;vertical-align:top;"">{value}</td></tr>";

        var fechaStr = c.FechaEntregaSolicitada.ToString("dddd, d 'de' MMMM yyyy", CultureInfo.GetCultureInfo("es-ES"));
        var titulo = c.EsRecordatorio ? "Recordatorio — solicitud de abastecimiento" : "Solicitud de abastecimiento";
        var intro = c.EsRecordatorio
            ? $"Les recordamos con carácter urgente la solicitud pendiente de abastecimiento dirigida a <strong style=\"color:#0f172a;\">{E(c.ProveedorRazonSocial)}</strong>."
            : $"Estimado equipo de <strong style=\"color:#0f172a;\">{E(c.ProveedorRazonSocial)}</strong>, solicitamos el siguiente abastecimiento.";

        return $@"<!DOCTYPE html>
<html lang=""es"">
<head><meta charset=""utf-8"" /><meta name=""viewport"" content=""width=device-width,initial-scale=1"" /></head>
<body style=""margin:0;padding:0;background:#eef2f6;font-family:'Segoe UI',Roboto,'Helvetica Neue',Arial,sans-serif;font-size:15px;color:#0f172a;line-height:1.55;"">
  <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""background:#eef2f6;padding:32px 16px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""max-width:560px;background:#ffffff;border:1px solid #e2e8f0;"">
          <tr><td style=""height:4px;background:#0f172a;line-height:4px;font-size:0;"">&nbsp;</td></tr>
          <tr>
            <td style=""padding:28px 28px 8px 28px;"">
              <p style=""margin:0;font-size:10px;font-weight:700;letter-spacing:0.2em;text-transform:uppercase;color:#94a3b8;"">Clínica Dermatológica</p>
              <h1 style=""margin:8px 0 0 0;font-size:20px;font-weight:700;letter-spacing:0.04em;text-transform:uppercase;color:#0f172a;"">{E(titulo)}</h1>
              <p style=""margin:12px 0 0 0;font-size:13px;color:#64748b;"">{intro}</p>
            </td>
          </tr>
          <tr>
            <td style=""padding:20px 28px 4px 28px;"">
              <p style=""margin:0 0 8px 0;font-size:10px;font-weight:700;letter-spacing:0.18em;text-transform:uppercase;color:#64748b;"">Detalle</p>
              <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""border-collapse:collapse;border:1px solid #e2e8f0;"">
                {Cell("Producto", E(c.ProductoNombre))}
                {Cell("Cantidad solicitada", $"<strong style=\"font-size:16px;color:#0f172a;\">{c.CantidadSolicitada} unidades</strong>")}
                {Cell("Fecha de entrega deseada", $"<strong>{E(fechaStr)}</strong>")}
                {Cell("Solicitante (clínica)", E(c.SolicitanteNombre), last: true)}
              </table>
            </td>
          </tr>
          <tr>
            <td style=""padding:24px 28px 28px 28px;"">
              <p style=""margin:0;font-size:13px;color:#475569;"">Quedamos atentos a su confirmación de <strong>disponibilidad</strong>, <strong>cantidad definitiva</strong> y <strong>condiciones de entrega</strong>.</p>
              <p style=""margin:16px 0 0 0;font-size:11px;color:#94a3b8;line-height:1.45;"">Mensaje generado por el portal de la clínica.</p>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
    }
}
