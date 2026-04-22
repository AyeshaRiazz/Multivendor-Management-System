using iTextSharp.text;
using iTextSharp.text.pdf;
using MultiVendorSystem.Models;
using System;
using System.IO;

namespace MultiVendorSystem.Services
{
    public class InvoiceService
    {
        // Safe RGB colors (NO BaseColor.Gray / White shortcuts)
        private static readonly BaseColor HeaderBlue = new BaseColor(41, 128, 185);
        private static readonly BaseColor LightGray = new BaseColor(245, 245, 245);
        private static readonly BaseColor DarkText = new BaseColor(44, 62, 80);
        private static readonly BaseColor White = new BaseColor(255, 255, 255);
        private static readonly BaseColor Gray = new BaseColor(128, 128, 128);

        public string GenerateInvoice(Order order)
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "MultiVendor_Invoices"
            );

            Directory.CreateDirectory(folder);

            string filename = "Invoice_Order" + order.OrderId + "_" +
                               DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";

            string path = Path.Combine(folder, filename);

            Document doc = new Document(PageSize.A4, 50, 50, 40, 40);
            FileStream fs = new FileStream(path, FileMode.Create);
            PdfWriter writer = PdfWriter.GetInstance(doc, fs);

            doc.Open();
            AddContent(doc, order, writer);
            doc.Close();
            fs.Close();

            return path;
        }

        private static void AddContent(Document doc, Order order, PdfWriter writer)
        {
            Font fontTitle = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 22, White);
            Font fontHead = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, DarkText);
            Font fontBody = FontFactory.GetFont(FontFactory.HELVETICA, 10, DarkText);
            Font fontSmall = FontFactory.GetFont(FontFactory.HELVETICA, 9, Gray);

            // ── Banner ─────────────────────────────
            PdfPTable banner = new PdfPTable(1);
            banner.WidthPercentage = 100;

            PdfPCell bannerCell = new PdfPCell(new Phrase("MULTI-VENDOR SYSTEM", fontTitle));
            bannerCell.BackgroundColor = HeaderBlue;
            bannerCell.HorizontalAlignment = Element.ALIGN_CENTER;
            bannerCell.Padding = 14;
            bannerCell.Border = Rectangle.NO_BORDER;

            banner.AddCell(bannerCell);
            doc.Add(banner);

            doc.Add(new Paragraph(" "));

            // ── Invoice Info ───────────────────────
            doc.Add(new Paragraph("INVOICE",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, DarkText)));

            doc.Add(new Paragraph("Order #: " + order.OrderId, fontBody));
            doc.Add(new Paragraph("Date   : " + order.OrderDate.ToString("dd MMM yyyy hh:mm tt"), fontBody));
            doc.Add(new Paragraph("Vendor : " + order.VendorName, fontBody));
            doc.Add(new Paragraph(" "));

            // ── Customer ───────────────────────────
            doc.Add(new Paragraph("BILLED TO", fontHead));
            doc.Add(new Paragraph(order.CustomerName, fontBody));
            doc.Add(new Paragraph(" "));

            // ── Table ──────────────────────────────
            PdfPTable table = new PdfPTable(new float[] { 3f, 1f, 1.5f, 1.5f });
            table.WidthPercentage = 100;

            AddTableHeader(table, "Product", fontHead);
            AddTableHeader(table, "Qty", fontHead);
            AddTableHeader(table, "Unit Price", fontHead);
            AddTableHeader(table, "Total", fontHead);

            AddTableRow(table, order.ProductName, fontBody, LightGray);
            AddTableRow(table, order.Quantity + " " + order.Unit, fontBody, LightGray);
            AddTableRow(table, "PKR " + order.UnitPrice.ToString("N2"), fontBody, LightGray);
            AddTableRow(table, "PKR " + order.TotalAmount.ToString("N2"), fontBody, LightGray);

            doc.Add(table);
            doc.Add(new Paragraph(" "));

            // ── Summary ────────────────────────────
            PdfPTable summary = new PdfPTable(new float[] { 3f, 1.5f });
            summary.WidthPercentage = 60;
            summary.HorizontalAlignment = Element.ALIGN_RIGHT;

            AddSummaryRow(summary, "Sub-Total", "PKR " + order.TotalAmount.ToString("N2"), fontBody);
            AddSummaryRow(summary, "Payment Made", "PKR " + order.PaymentAmount.ToString("N2"), fontBody);
            AddSummaryRow(summary, "Change", "PKR " + order.Change.ToString("N2"), fontHead);

            doc.Add(summary);
            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph("Status: " + order.Status, fontHead));
            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph("Thank you for your purchase!", fontSmall));
            doc.Add(new Paragraph("This is a system-generated invoice.", fontSmall));
        }

        private static void AddTableHeader(PdfPTable t, string text, Font f)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, f));
            cell.BackgroundColor = HeaderBlue;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 8;

            cell.Phrase.Font.Color = White;

            t.AddCell(cell);
        }

        private static void AddTableRow(PdfPTable t, string text, Font f, BaseColor bg)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, f));
            cell.BackgroundColor = bg;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 6;

            t.AddCell(cell);
        }

        private static void AddSummaryRow(PdfPTable t, string label, string value, Font f)
        {
            PdfPCell c1 = new PdfPCell(new Phrase(label, f));
            c1.Padding = 5;
            c1.Border = Rectangle.BOTTOM_BORDER;

            PdfPCell c2 = new PdfPCell(new Phrase(value, f));
            c2.Padding = 5;
            c2.Border = Rectangle.BOTTOM_BORDER;
            c2.HorizontalAlignment = Element.ALIGN_RIGHT;

            t.AddCell(c1);
            t.AddCell(c2);
        }
    }
}