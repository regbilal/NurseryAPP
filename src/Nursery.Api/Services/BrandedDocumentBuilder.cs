using System.Net;
using System.Text;

namespace Nursery.Api.Services;

/// <summary>Shared HTML shell for receipts, weekly reports, and other generated documents.</summary>
public static class BrandedDocumentBuilder
{
    public static void WriteDocumentStart(StringBuilder sb, string lang, string dir, string title, string? logoDataUri)
    {
        var esc = static (string? s) => WebUtility.HtmlEncode(s ?? "");
        sb.Append("<!DOCTYPE html><html lang=\"").Append(ReceiptTexts.NormalizeLang(lang)).Append("\" dir=\"").Append(dir).Append("\"><head>");
        sb.Append("<meta charset=\"utf-8\" /><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
        sb.Append("<title>").Append(esc(title)).Append("</title>");
        sb.Append("<style>");
        sb.Append("body{font-family:system-ui,Segoe UI,Tahoma,Arial,sans-serif;margin:0;padding:24px;background:#f6f4ef;color:#1a1a1a;");
        sb.Append("-webkit-print-color-adjust:exact;print-color-adjust:exact}");
        sb.Append(".card{position:relative;max-width:520px;margin:0 auto;background:#fff;border-radius:16px;padding:28px;box-shadow:0 8px 32px rgba(0,0,0,.08);overflow:hidden}");
        sb.Append(".card-body{position:relative;z-index:1}");
        if (!string.IsNullOrEmpty(logoDataUri))
        {
            var safe = logoDataUri.Replace("\"", "%22");
            sb.Append("img.watermark{position:absolute;left:50%;top:50%;transform:translate(-50%,-50%);width:min(72%,300px);height:auto;");
            sb.Append("max-height:75%;object-fit:contain;opacity:.12;z-index:0;pointer-events:none;");
            sb.Append("-webkit-print-color-adjust:exact;print-color-adjust:exact}");
            sb.Append(".logo-header{display:block;max-height:88px;max-width:220px;object-fit:contain;margin:0 0 16px;");
            sb.Append("-webkit-print-color-adjust:exact;print-color-adjust:exact}");
        }
        sb.Append("h1{margin:0 0 8px;font-size:1.5rem;color:#1E5F74}.muted{color:#666;font-size:.9rem}");
        sb.Append("table{width:100%;border-collapse:collapse;margin-top:20px}th,td{text-align:start;padding:10px 0;border-bottom:1px solid #eee;vertical-align:top}");
        sb.Append("th{width:42%;font-weight:600;color:#444}.total{font-size:1.35rem;font-weight:800;color:#1E5F74}");
        sb.Append(".prose{line-height:1.55;font-size:1rem;margin-top:12px}");
        sb.Append("footer{margin-top:24px;font-size:.85rem;color:#888;text-align:center}");
        sb.Append("@media print{body{background:#fff}.card{box-shadow:none;border-radius:0}");
        sb.Append("img.watermark{opacity:.16}.logo-header{max-height:96px}}");
        sb.Append("</style></head><body><div class=\"card\">");
        if (!string.IsNullOrEmpty(logoDataUri))
        {
            var safe = logoDataUri.Replace("\"", "%22");
            sb.Append("<img class=\"watermark\" src=\"").Append(safe).Append("\" alt=\"\" aria-hidden=\"true\" />");
            sb.Append("<div class=\"card-body\">");
            sb.Append("<img class=\"logo-header\" src=\"").Append(safe).Append("\" alt=\"\" />");
        }
        else
        {
            sb.Append("<div class=\"card-body\">");
        }
    }

    public static void WriteDocumentEnd(StringBuilder sb, string footerText)
    {
        var esc = static (string? s) => WebUtility.HtmlEncode(s ?? "");
        sb.Append("<footer>").Append(esc(footerText)).Append("</footer>");
        sb.Append("</div></div></body></html>");
    }
}
