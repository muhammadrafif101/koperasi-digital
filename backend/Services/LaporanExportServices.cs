using System.Globalization;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace KoperasiAPI.Services;

public class LaporanExportRequest
{
    public string NamaKoperasi { get; set; } = "KSP Sejahtera Digital";
    public string AlamatKoperasi { get; set; } = string.Empty;
    public string JudulLaporan { get; set; } = "Laporan";
    public string NamaSheet { get; set; } = "Laporan";
    public string PrintedBy { get; set; } = "-";
    public Dictionary<string, string> RingkasanFilter { get; set; } = new();
    public List<string> Headers { get; set; } = new();
    public List<float>? LebarKolomPdf { get; set; } // Rasio lebar tiap kolom untuk PDF
    public List<List<object?>> Rows { get; set; } = new();
    public Dictionary<string, string>? RingkasanFooter { get; set; } // Total / rekap di bawah tabel
}

public class LaporanExportService
{
    private static readonly CultureInfo IdCulture = new("id-ID");

    // 1. GENERATE EXCEL (.xlsx) dengan ClosedXML
    public byte[] BuatExcel(LaporanExportRequest req)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(req.NamaSheet.Length > 31 ? req.NamaSheet[..31] : req.NamaSheet);
        int colCount = Math.Max(req.Headers.Count, 1);
        var printedAt = DateTime.UtcNow.AddHours(7).ToString("dd/MM/yyyy HH:mm:ss") + " WIB";

        // Kop Koperasi & Judul
        ws.Range(1, 1, 1, colCount).Merge();
        ws.Cell(1, 1).Value = req.NamaKoperasi.ToUpperInvariant();
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;

        ws.Range(2, 1, 2, colCount).Merge();
        ws.Cell(2, 1).Value = req.JudulLaporan;
        ws.Cell(2, 1).Style.Font.Bold = true;
        ws.Cell(2, 1).Style.Font.FontSize = 11;

        // Ringkasan Filter (sama seperti di Laravel lo!)
        int row = 4;
        foreach (var kv in req.RingkasanFilter)
        {
            ws.Cell(row, 1).Value = kv.Key;
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 2).Value = kv.Value;
            row++;
        }
        ws.Cell(row, 1).Value = "Dicetak";
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Cell(row, 2).Value = $"{printedAt} oleh {req.PrintedBy}";
        row += 2;

        // Header Tabel
        int headerRow = row;
        for (int c = 0; c < req.Headers.Count; c++)
        {
            var cell = ws.Cell(headerRow, c + 1);
            cell.Value = req.Headers[c];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#065F46");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }
        ws.SheetView.FreezeRows(headerRow);

        // Isi Data
        int dataRow = headerRow + 1;
        foreach (var r in req.Rows)
        {
            for (int c = 0; c < r.Count; c++)
            {
                var cell = ws.Cell(dataRow, c + 1);
                var val = r[c];
                switch (val)
                {
                    case null:
                        cell.Value = "-";
                        break;
                    case decimal dec:
                        cell.Value = dec;
                        cell.Style.NumberFormat.Format = "#,##0";
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        break;
                    case int num:
                        cell.Value = num;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        break;
                    default:
                        // Paksa teks (supaya NIK 16 digit & No Telepon tidak berubah jadi 1.23E+15!)
                        cell.Value = val.ToString();
                        break;
                }
            }
            dataRow++;
        }

        // Border seluruh tabel
        int lastDataRow = Math.Max(dataRow - 1, headerRow);
        ws.Range(headerRow, 1, lastDataRow, colCount).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(headerRow, 1, lastDataRow, colCount).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        // Ringkasan Total di bawah tabel (jika ada)
        if (req.RingkasanFooter != null && req.RingkasanFooter.Count > 0)
        {
            int footRow = lastDataRow + 2;
            foreach (var kv in req.RingkasanFooter)
            {
                ws.Cell(footRow, 1).Value = kv.Key;
                ws.Cell(footRow, 1).Style.Font.Bold = true;
                ws.Cell(footRow, 2).Value = kv.Value;
                ws.Cell(footRow, 2).Style.Font.Bold = true;
                footRow++;
            }
        }

        try { ws.Columns().AdjustToContents(); }
        catch { ws.Columns().Width = 18; }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    // 2. GENERATE PDF (.pdf) A4 Landscape dengan QuestPDF
    public byte[] BuatPdf(LaporanExportRequest req)
    {
        var printedAt = DateTime.UtcNow.AddHours(7).ToString("dd/MM/yyyy HH:mm:ss") + " WIB";
        var weights = req.LebarKolomPdf ?? Enumerable.Repeat(1f, req.Headers.Count).ToList();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.0f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(8.5f).FontColor("#111827"));

                // HEADER (Kop Koperasi + Filter + Garis Ganda ala KSP)
                page.Header().Column(col =>
                {
                    col.Item().Text(req.NamaKoperasi.ToUpperInvariant()).Bold().FontSize(14).FontColor("#064E3B");
                    if (!string.IsNullOrWhiteSpace(req.AlamatKoperasi))
                        col.Item().Text(req.AlamatKoperasi).FontSize(8).FontColor("#4B5563");

                    col.Item().PaddingTop(3).Text(req.JudulLaporan).Bold().FontSize(11);

                    // Metadata filter dalam 2 kolom rapi
                    col.Item().PaddingTop(4).Table(meta =>
                    {
                        meta.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });

                        var items = req.RingkasanFilter.ToList();
                        items.Add(new KeyValuePair<string, string>("Total Data", $"{req.Rows.Count:N0} baris"));
                        items.Add(new KeyValuePair<string, string>("Dicetak Oleh", $"{req.PrintedBy} ({printedAt})"));

                        foreach (var item in items)
                        {
                            meta.Cell().PaddingVertical(1).Text(t =>
                            {
                                t.Span($"{item.Key}: ").Bold().FontSize(8);
                                t.Span(item.Value).FontSize(8);
                            });
                        }
                    });

                    col.Item().PaddingTop(4).LineHorizontal(1.5f).LineColor("#111827");
                    col.Item().PaddingTop(1).LineHorizontal(0.5f).LineColor("#111827");
                });

                // CONTENT (Tabel Data + Ringkasan + End of report)
                page.Content().PaddingTop(8).Column(col =>
                {
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (var w in weights)
                                columns.RelativeColumn(w);
                        });

                        table.Header(header =>
                        {
                            foreach (var h in req.Headers)
                            {
                                header.Cell()
                                    .Background("#F1F5F9")
                                    .BorderTop(1).BorderBottom(1.5f).BorderColor("#111827")
                                    .Padding(4)
                                    .AlignCenter()
                                    .Text(h).Bold().FontSize(8);
                            }
                        });

                        if (req.Rows.Count == 0)
                        {
                            table.Cell().ColumnSpan((uint)req.Headers.Count)
                                .Padding(12).AlignCenter()
                                .Text("Tidak ada data untuk filter yang dipilih.").Italic().FontColor("#6B7280");
                        }
                        else
                        {
                            for (int i = 0; i < req.Rows.Count; i++)
                            {
                                var r = req.Rows[i];
                                var bg = i % 2 == 1 ? "#F9FAFB" : "#FFFFFF";

                                for (int c = 0; c < r.Count; c++)
                                {
                                    var val = r[c];
                                    var cell = table.Cell()
                                        .Background(bg)
                                        .BorderBottom(0.5f).BorderColor("#CBD5E1")
                                        .PaddingVertical(3.5f).PaddingHorizontal(3);

                                    if (val is decimal dec)
                                        cell.AlignRight().Text("Rp " + dec.ToString("N0", IdCulture)).FontSize(8);
                                    else if (val is int num)
                                        cell.AlignCenter().Text(num.ToString()).FontSize(8);
                                    else
                                        cell.Text(val?.ToString() ?? "-").FontSize(8);
                                }
                            }
                        }
                    });

                    if (req.RingkasanFooter != null && req.RingkasanFooter.Count > 0)
                    {
                        col.Item().PaddingTop(8).Background("#ECFDF5").Border(0.5f).BorderColor("#A7F3D0").Padding(6).Row(row =>
                        {
                            foreach (var kv in req.RingkasanFooter)
                            {
                                row.RelativeItem().Text(t =>
                                {
                                    t.Span($"{kv.Key}: ").Bold().FontSize(8.5f);
                                    t.Span(kv.Value).Bold().FontSize(8.5f).FontColor("#065F46");
                                });
                            }
                        });
                    }

                    col.Item().PaddingTop(8).Text("*** End of report ***").Italic().FontSize(8).FontColor("#4B5563");
                });

                // FOOTER (Nomor Halaman Otomatis)
                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text($"Printed: {printedAt} by {req.PrintedBy}").FontSize(7.5f).FontColor("#6B7280");
                    row.AutoItem().Text(t =>
                    {
                        t.DefaultTextStyle(s => s.FontSize(7.5f).FontColor("#6B7280"));
                        t.Span("Halaman ");
                        t.CurrentPageNumber();
                        t.Span(" dari ");
                        t.TotalPages();
                    });
                });
            });
        }).GeneratePdf();
    }
}