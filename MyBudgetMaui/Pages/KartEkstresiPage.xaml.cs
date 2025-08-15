using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
//using Microsoft.Maui.Controls;
//using Microsoft.Maui.Storage;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MailKit.Net.Smtp;
using MimeKit;
//using MyBudgetMaui.Models; // PickItem
using SpreadsheetDocument = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument;
using XlsxCell = DocumentFormat.OpenXml.Spreadsheet.Cell;
using XlsxCellValues = DocumentFormat.OpenXml.Spreadsheet.CellValues;

// QuestPDF – ad çakýþmalarýný engelle
using QColors = QuestPDF.Helpers.Colors;
using QContainer = QuestPDF.Infrastructure.IContainer;
namespace MyBudgetMaui.Pages
{
    public partial class KartEkstresiPage : ContentPage
    {
        public ObservableCollection<PickItem> Kartlar { get; } = new();
        public ObservableCollection<string> Donemler { get; } = new();
        public ObservableCollection<EkstreRow> Satirlar { get; } = new();

        public KartEkstresiPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await KartlariYukleAsync();
            await DonemleriYukleAsync(); // tüm kartlar için (ilk açýlýþ)
        }
        private static async Task<int> GetKesimGunuAsync(SqlConnection conn, int kartId)
        {
            // Kartlar tablosunda KesimGunu INT kolonu varsa oradan oku; yoksa 18
            try
            {
                using var cmd = new SqlCommand("SELECT TOP 1 KesimGunu FROM dbo.Kartlar WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", kartId);
                var o = await cmd.ExecuteScalarAsync();
                if (o != null && o != DBNull.Value)
                {
                    var v = Convert.ToInt32(o);
                    if (v >= 1 && v <= 28) return v;        // güvenli aralýk
                }
            }
            catch { /* görmezden gel */ }
            return 18;
        }
        // --- YÜKLE ---
        private async Task KartlariYukleAsync()
        {
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                Kartlar.Clear();
                using var cmd = new SqlCommand("SELECT Id, KartAdi FROM dbo.Kartlar ORDER BY KartAdi", conn);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                    Kartlar.Add(new PickItem { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });

                PckKart.ItemsSource = Kartlar;
            }
            catch (Exception ex) { await DisplayAlert("Hata", ex.Message, "Tamam"); }
        }

        private async Task DonemleriYukleAsync(int? kartId = null)
        {
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                Donemler.Clear();
                var sql = @"
SELECT DISTINCT d FROM (
   SELECT FORMAT(h.Tarih,'yyyy-MM') AS d
   FROM dbo.Harcamalar h
   /**kart**/
   UNION
   SELECT t.Ay AS d
   FROM dbo.Taksitler t
   JOIN dbo.Harcamalar h ON h.Id = t.HarcamaId
   /**kart**/
) x
ORDER BY d DESC";
                sql = sql.Replace("/**kart**/", kartId.HasValue ? "WHERE h.KartId=@k" : "");

                using var cmd = new SqlCommand(sql, conn);
                if (kartId.HasValue) cmd.Parameters.AddWithValue("@k", kartId.Value);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                    Donemler.Add(rdr.IsDBNull(0) ? "" : rdr.GetString(0));

                PckDonem.ItemsSource = Donemler;
            }
            catch (Exception ex) { await DisplayAlert("Hata", ex.Message, "Tamam"); }
        }

        // Kart deðiþirse dönemleri o karta göre daralt (isteðe baðlý)


        private async void PckKart_SelectedIndexChanged(object sender, EventArgs e)
        {
            var kart = PckKart.SelectedItem as PickItem;
            await DonemleriYukleAsync(kart?.Id);
        }

        // --- LÝSTELE ---
        private async void BtnListele_Clicked(object? sender, EventArgs e)
        {
            var kart = PckKart.SelectedItem as PickItem;
            var donem = PckDonem.SelectedItem as string;
            if (kart == null) { await DisplayAlert("Uyarý", "Kart seçiniz.", "Tamam"); return; }

            SetBusy(true);
            Satirlar.Clear();

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                // --- KESÝM GÜNÜ ve PENCERE HESABI ---
                int cut = await GetKesimGunuAsync(conn, kart.Id);        // örn 18
                                                                         // donem boþsa bugünün ayý
                var baseMonth = DateTime.ParseExact((donem ?? DateTime.Today.ToString("yyyy-MM")) + "-01",
                                                    "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                var periodEnd = new DateTime(baseMonth.Year, baseMonth.Month,
                                    Math.Min(cut, DateTime.DaysInMonth(baseMonth.Year, baseMonth.Month)));
                var periodStart = periodEnd.AddMonths(-1);               // [start, end)


                const string sql = @"

WITH Rows AS (
  -- PEÞÝN / TEK ÇEKÝM
  SELECT 
    h.Id  AS RefId,
    'Harcama' AS Tip,
    h.Tarih AS Tarih,                    -- GÖRÜNEN + SIRALAMA TARÝHÝ
    @donem AS Donem,
    h.Tutar,
    ISNULL(kat.Ad,'') AS Kategori,
    ISNULL(mk.Ad,'')  AS Market,
    ISNULL(h.Aciklama,'') AS Aciklama,
    NULL AS TaksitNo,
    NULL AS ToplamTaksit,
    CAST(NULL AS bit) AS Odendi
  FROM dbo.Harcamalar h
  LEFT JOIN dbo.Kategoriler kat ON kat.Id = h.KategoriId
  LEFT JOIN dbo.Marketler   mk  ON mk.Id = h.MarketId
  WHERE h.KartId = @kartId
    AND (h.TaksitSayisi IS NULL OR h.TaksitSayisi = 1)
    AND h.Tarih >= @pStart AND h.Tarih < @pEnd    -- kesim penceresi

  UNION ALL

  -- ÇOK TAKSÝTLÝ
  SELECT 
    t.Id AS RefId,
    'Taksit' AS Tip,
    h.Tarih AS Tarih,                                -- GÖRÜNEN + SIRALAMA TARÝHÝ
    @donem AS Donem,
    t.Tutar,
    ISNULL(kat.Ad,'') AS Kategori,
    ISNULL(mk.Ad,'')  AS Market,
    ISNULL(h.Aciklama,'') AS Aciklama,
    t.TaksitNo,
    h.TaksitSayisi AS ToplamTaksit,
    ISNULL(t.Odendi,0) AS Odendi
  FROM dbo.Taksitler t
  JOIN dbo.Harcamalar h ON h.Id = t.HarcamaId
  LEFT JOIN dbo.Kategoriler kat ON kat.Id = h.KategoriId
  LEFT JOIN dbo.Marketler   mk  ON mk.Id = COALESCE(t.MarketId, h.MarketId)
  WHERE h.KartId = @kartId
    AND h.TaksitSayisi IS NOT NULL AND h.TaksitSayisi > 1
    AND TRY_CONVERT(date, t.Ay + '-01') >= @pStart   -- pencere t.Ay ile belirlenir
    AND TRY_CONVERT(date, t.Ay + '-01') <  @pEnd
)
SELECT RefId, Tip, Tarih, Donem, Kategori, Market, Aciklama, Tutar, TaksitNo, ToplamTaksit, Odendi
FROM Rows
ORDER BY Tarih, RefId;
";



                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@kartId", kart.Id);
                cmd.Parameters.AddWithValue("@donem", (object?)(donem ?? baseMonth.ToString("yyyy-MM")) ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pStart", periodStart.Date);
                cmd.Parameters.AddWithValue("@pEnd", periodEnd.Date);

                using var rdr = await cmd.ExecuteReaderAsync();

                int oRefId = rdr.GetOrdinal("RefId");
                int oTip = rdr.GetOrdinal("Tip");
                int oTarih = rdr.GetOrdinal("Tarih");        // DateTime
                int oDonem = rdr.GetOrdinal("Donem");        // string
                int oKategori = rdr.GetOrdinal("Kategori");
                int oMarket = rdr.GetOrdinal("Market");
                int oAciklama = rdr.GetOrdinal("Aciklama");
                int oTutar = rdr.GetOrdinal("Tutar");
                int oTaksitNo = rdr.GetOrdinal("TaksitNo");
                int oToplamTaksit = rdr.GetOrdinal("ToplamTaksit");
                int oOdendi = rdr.GetOrdinal("Odendi");

                while (await rdr.ReadAsync())
                {
                    Satirlar.Add(new EkstreRow
                    {
                        RefId = rdr.GetInt32(oRefId),
                        Tip = rdr.IsDBNull(oTip) ? "" : rdr.GetString(oTip),

                        Tarih = rdr.IsDBNull(oTarih) ? DateTime.MinValue : rdr.GetDateTime(oTarih),  // <--

                        Donem = rdr.IsDBNull(oDonem) ? "" : rdr.GetString(oDonem),
                        Kategori = rdr.IsDBNull(oKategori) ? "" : rdr.GetString(oKategori),
                        Market = rdr.IsDBNull(oMarket) ? "" : rdr.GetString(oMarket),
                        Aciklama = rdr.IsDBNull(oAciklama) ? "" : rdr.GetString(oAciklama),
                        Tutar = rdr.IsDBNull(oTutar) ? 0m : rdr.GetDecimal(oTutar),
                        TaksitNo = rdr.IsDBNull(oTaksitNo) ? (int?)null : rdr.GetInt32(oTaksitNo),
                        ToplamTaksit = rdr.IsDBNull(oToplamTaksit) ? (int?)null : rdr.GetInt32(oToplamTaksit),
                        Odendi = !rdr.IsDBNull(oOdendi) && rdr.GetBoolean(oOdendi),
                    });
                }




                /* using var rdr = await cmd.ExecuteReaderAsync();
                 while (await rdr.ReadAsync())
                 {
                     Satirlar.Add(new EkstreRow
                     {
                         RefId = rdr.GetInt32(0),
                         Tip = rdr.IsDBNull(1) ? "" : rdr.GetString(1),

                       //  IslemTarihi = rdr.IsDBNull(2) ? DateTime.MinValue : rdr.GetDateTime(2), // pencere tarihi
                         Tarih = rdr.IsDBNull(2) ? DateTime.MinValue : rdr.GetDateTime(3), // GÖRÜNEN TARÝH

                         Donem = rdr.IsDBNull(3) ? "" : rdr.GetString(4),
                         Kategori = rdr.IsDBNull(4) ? "" : rdr.GetString(5),
                         Market = rdr.IsDBNull(5) ? "" : rdr.GetString(6),
                         Aciklama = rdr.IsDBNull(6) ? "" : rdr.GetString(7),
                         Tutar = rdr.IsDBNull(7) ? 0m : rdr.GetDecimal(8),
                         TaksitNo = rdr.IsDBNull(8) ? (int?)null : rdr.GetInt32(9),
                         ToplamTaksit = rdr.IsDBNull(9) ? (int?)null : rdr.GetInt32(10),
                         Odendi = !rdr.IsDBNull(10) && rdr.GetBoolean(11)
                     });

                 }*/


            }
            catch (Exception ex) { await DisplayAlert("Hata", ex.Message, "Tamam"); }
            finally { SetBusy(false); }


            // Özet ve butonlar
            var toplam = Satirlar.Sum(x => x.Tutar);
            var taksitSay = Satirlar.Count(x => x.Tip == "Taksit");
            LblToplam.Text = $"Toplam: {toplam:N2}";
            LblTaksitBilgi.Text = taksitSay > 0 ? $"Taksit kalemi: {taksitSay}" : "";
            bool any = Satirlar.Any();
            this.FindByName<Button>("BtnExcel").IsEnabled = any;
            this.FindByName<Button>("BtnPdf").IsEnabled = any;
            this.FindByName<Button>("BtnEmail").IsEnabled = any;
        }

        // --- EXCEL ---
        private async void BtnExcel_Clicked(object? sender, EventArgs e)
        {
            if (!Satirlar.Any()) return;

            var file = Path.Combine(FileSystem.AppDataDirectory,
                        $"KartEkstresi_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

            try
            {
                using var doc = SpreadsheetDocument.Create(file, SpreadsheetDocumentType.Workbook);
                var wb = doc.AddWorkbookPart(); wb.Workbook = new Workbook();
                var wsPart = wb.AddNewPart<WorksheetPart>();
                var sheetData = new SheetData(); wsPart.Worksheet = new Worksheet(sheetData);

                var sheets = doc.WorkbookPart!.Workbook.AppendChild(new Sheets());
                sheets.Append(new Sheet { Id = doc.WorkbookPart.GetIdOfPart(wsPart), SheetId = 1, Name = "Ekstre" });

                // Header
                var header = new Row();
                foreach (var h in new[] { "Tarih", "Dönem", "Tip", "Kategori", "Market", "Açýklama", "Tutar" })
                    header.Append(new XlsxCell { DataType = CellValues.String, CellValue = new CellValue(h) });
                sheetData.Append(header);

                // Rows
                foreach (var s in Satirlar)
                {
                    var r = new Row();
                    r.Append(Str(s.Tarih.ToString("yyyy-MM-dd")));
                    r.Append(Str(s.Donem));
                    r.Append(Str(s.Tip));
                    r.Append(Str(s.Kategori));
                    r.Append(Str(s.Market));
                    r.Append(Str(s.Aciklama));
                    r.Append(new XlsxCell { DataType = CellValues.Number, CellValue = new CellValue(s.Tutar.ToString(CultureInfo.InvariantCulture)) });
                    sheetData.Append(r);
                }

                wb.Workbook.Save();
                await DisplayAlert("Excel", $"Dosya oluþturuldu:\n{file}", "Tamam");

                // Paylaþ/aç
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Kart Ekstresi (Excel)",
                    File = new ShareFile(file)
                });
            }
            catch (Exception ex) { await DisplayAlert("Hata", ex.Message, "Tamam"); }

            static XlsxCell Str(string v) => new XlsxCell { DataType = CellValues.String, CellValue = new CellValue(v ?? "") };
        }

        // --- PDF ---
        private async void BtnPdf_Clicked(object? sender, EventArgs e)
        {
            if (!Satirlar.Any()) return;

            QuestPDF.Settings.License = LicenseType.Community;

            var file = Path.Combine(FileSystem.AppDataDirectory,
                        $"KartEkstresi_{DateTime.Now:yyyyMMdd_HHmm}.pdf");

            try
            {
                var rows = Satirlar.ToList();
                var toplam = rows.Sum(x => x.Tutar);

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(20);
                        page.Header().Text("Kart Ekstresi").SemiBold().FontSize(18);
                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(2); // Tarih
                                c.RelativeColumn();  // Dönem
                                c.RelativeColumn();  // Tip
                                c.RelativeColumn(2); // Kategori
                                c.RelativeColumn(2); // Market
                                c.RelativeColumn(3); // Açýklama
                                c.RelativeColumn();  // Tutar
                            });

                            // Header
                            void H(string t) => table.Header(h => h.Cell().Element(CellStyle).Text(t).SemiBold());
                            H("Tarih"); H("Dönem"); H("Tip"); H("Kategori"); H("Market"); H("Açýklama"); H("Tutar");

                            // Rows
                            foreach (var s in rows)
                            {
                                table.Cell().Element(CellStyle).Text(s.IslemTarihi.ToString("yyyy-MM-dd"));
                                table.Cell().Element(CellStyle).Text(s.Donem);
                                table.Cell().Element(CellStyle).Text(s.Tip);
                                table.Cell().Element(CellStyle).Text(s.Kategori);
                                table.Cell().Element(CellStyle).Text(s.Market);
                                table.Cell().Element(CellStyle).Text(s.Aciklama ?? "");
                                table.Cell().Element(CellStyle).AlignRight().Text($"{s.Tutar:N2}");
                            }

                            static QContainer CellStyle(QContainer c) => c.PaddingVertical(2).PaddingHorizontal(4).BorderBottom(1).BorderColor(QColors.Grey.Lighten2);
                        });
                        page.Footer().AlignRight().Text(text =>
                        {
                            text.Span("Toplam: ").SemiBold();
                            text.Span($"{toplam:N2}");
                        });
                    });
                }).GeneratePdf(file);

                await DisplayAlert("PDF", $"Dosya oluþturuldu:\n{file}", "Tamam");
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Kart Ekstresi (PDF)",
                    File = new ShareFile(file)
                });
            }
            catch (Exception ex) { await DisplayAlert("Hata", ex.Message, "Tamam"); }
        }

        // --- E-POSTA (opsiyonel) ---
        private async void BtnEmail_Clicked(object? sender, EventArgs e)
        {
            if (!Satirlar.Any()) return;

            var to = await DisplayPromptAsync("E-posta", "Gönderilecek adres:", "Gönder", "Ýptal", keyboard: Keyboard.Email);
            if (string.IsNullOrWhiteSpace(to)) return;

            // Önce geçici dosyalar üret (xlsx + pdf)
            this.FindByName<Button>("BtnExcel").SendClicked(); // küçük trick yok; doðrudan üretelim:
            var excelPath = Path.Combine(FileSystem.AppDataDirectory, $"KartEkstresi_{DateTime.Now:yyyyMMdd_HHmm}_mail.xlsx");
            await ExportExcelTo(excelPath);

            var pdfPath = Path.Combine(FileSystem.AppDataDirectory, $"KartEkstresi_{DateTime.Now:yyyyMMdd_HHmm}_mail.pdf");
            await ExportPdfTo(pdfPath);

            try
            {
                // Basit SMTP ayarlarý (KENDÝ sunucu bilgilerinle doldur)
                var smtpHost = "smtp.yourhost.com";
                var smtpPort = 587;
                var useSsl = true;
                var user = "username";
                var pass = "password";
                var from = "noreply@yourhost.com";

                var msg = new MimeMessage();
                msg.From.Add(MailboxAddress.Parse(from));
                msg.To.Add(MailboxAddress.Parse(to));
                msg.Subject = "Kart Ekstresi";

                var body = new BodyBuilder { TextBody = "Kart ekstresi ektedir." };
                body.Attachments.Add(excelPath);
                body.Attachments.Add(pdfPath);
                msg.Body = body.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(smtpHost, smtpPort, useSsl);
                await client.AuthenticateAsync(user, pass);
                await client.SendAsync(msg);
                await client.DisconnectAsync(true);

                await DisplayAlert("E-posta", "Gönderildi.", "Tamam");
            }
            catch (Exception ex) { await DisplayAlert("E-posta Hatasý", ex.Message, "Tamam"); }
        }

        // Excel/PDF tekrar kullanýlabilir iç sürümler
        private async Task ExportExcelTo(string path)
        {
            await Task.Run(() =>
            {
                using var doc = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);
                var wb = doc.AddWorkbookPart(); wb.Workbook = new Workbook();
                var wsPart = wb.AddNewPart<WorksheetPart>();
                var sheetData = new SheetData(); wsPart.Worksheet = new Worksheet(sheetData);
                var sheets = doc.WorkbookPart!.Workbook.AppendChild(new Sheets());
                sheets.Append(new Sheet { Id = doc.WorkbookPart.GetIdOfPart(wsPart), SheetId = 1, Name = "Ekstre" });
                var header = new Row();
                foreach (var h in new[] { "Tarih", "Dönem", "Tip", "Kategori", "Market", "Açýklama", "Tutar" })
                    header.Append(new XlsxCell { DataType = CellValues.String, CellValue = new CellValue(h) });
                sheetData.Append(header);
                foreach (var s in Satirlar)
                {
                    var r = new Row();
                    r.Append(Str(s.IslemTarihi.ToString("yyyy-MM-dd")));
                    r.Append(Str(s.Donem)); r.Append(Str(s.Tip));
                    r.Append(Str(s.Kategori)); r.Append(Str(s.Market)); r.Append(Str(s.Aciklama));
                    r.Append(new XlsxCell { DataType = CellValues.Number, CellValue = new CellValue(s.Tutar.ToString(CultureInfo.InvariantCulture)) });
                    sheetData.Append(r);
                }
                wb.Workbook.Save();
                static XlsxCell Str(string v) => new XlsxCell { DataType = CellValues.String, CellValue = new CellValue(v ?? "") };
            });
        }

        private async Task ExportPdfTo(string path)
        {
            await Task.Run(() =>
            {
                QuestPDF.Settings.License = LicenseType.Community;
                var rows = Satirlar.ToList();
                var toplam = rows.Sum(x => x.Tutar);
                Document.Create(c =>
                {
                    c.Page(p =>
                    {
                        p.Margin(20);
                        p.Header().Text("Kart Ekstresi").SemiBold().FontSize(18);
                        p.Content().Table(t =>
                        {
                            t.ColumnsDefinition(col =>
                            {
                                col.RelativeColumn(2);
                                col.RelativeColumn();
                                col.RelativeColumn();
                                col.RelativeColumn(2);
                                col.RelativeColumn(2);
                                col.RelativeColumn(3);
                                col.RelativeColumn();
                            });
                            void H(string s) => t.Header(h => h.Cell().Padding(2).Text(s).SemiBold());
                            H("Tarih"); H("Dönem"); H("Tip"); H("Kategori"); H("Market"); H("Açýklama"); H("Tutar");
                            foreach (var s in rows)
                            {
                                t.Cell().Padding(2).Text(s.IslemTarihi.ToString("yyyy-MM-dd"));
                                t.Cell().Padding(2).Text(s.Donem);
                                t.Cell().Padding(2).Text(s.Tip);
                                t.Cell().Padding(2).Text(s.Kategori);
                                t.Cell().Padding(2).Text(s.Market);
                                t.Cell().Padding(2).Text(s.Aciklama ?? "");
                                t.Cell().Padding(2).AlignRight().Text($"{s.Tutar:N2}");
                            }
                        });
                        p.Footer().AlignRight().Text(text =>
                        {
                            text.Span("Toplam: ").SemiBold();
                            text.Span($"{toplam:N2}");
                        });
                    });
                }).GeneratePdf(path);
            });
        }

        private void SetBusy(bool b) { Busy.IsVisible = b; Busy.IsRunning = b; }

        // Toolbar
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (Navigation?.NavigationStack?.Count > 1)
                    await Navigation.PopToRootAsync();
                else if (Application.Current.MainPage is NavigationPage nav &&
                         nav.Navigation.NavigationStack.Count > 1)
                    await nav.PopToRootAsync();
                else
                    Application.Current.MainPage = new NavigationPage(new AnaMenuPage());
            }
            catch { }
        }
    }

    // DTO
    public class EkstreRow
    {
        public int RefId { get; set; }
        public string Tip { get; set; } = "";
        public DateTime IslemTarihi { get; set; }
        public DateTime Tarih { get; set; } = DateTime.MinValue; // Görünen tarih (Taksitler için Harcama Tarihi)
        public string Donem { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string Market { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public decimal Tutar { get; set; }
        public int? TaksitNo { get; set; }
        public int? ToplamTaksit { get; set; }
        public bool? Odendi { get; set; }

        public string Taksit => (TaksitNo.HasValue && ToplamTaksit.HasValue) ? $"{TaksitNo}/{ToplamTaksit}" : "";
    }
}

