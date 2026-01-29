using System;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using EntitiesLayer;

namespace BussinesLayer.Services
{
    public class PdfService // Marija Bilić
    {
        private readonly string _outputFolder;
        private readonly string _logoPath;

        public PdfService()
        {
            _outputFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Exports");
            if (!Directory.Exists(_outputFolder))
            {
                Directory.CreateDirectory(_outputFolder);
            }

            _logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");

            if (!File.Exists(_logoPath))
            {
                _logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo.png");
            }

            if (!File.Exists(_logoPath))
            {
                _logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            }
        }

        public string GenerateEventFlyer(Dogadaj dogadaj, string organizerName, string language = "HR")
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = $"PlanIt - {dogadaj.Naziv}";

            PdfPage page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont titleFont = new XFont("Verdana", 28);
            XFont normalFont = new XFont("Verdana", 12);
            XFont smallFont = new XFont("Verdana", 10);
            XFont headerFont = new XFont("Verdana", 11);

            XBrush pinkBrush = new XSolidBrush(XColor.FromArgb(255, 64, 129));
            XBrush blackBrush = XBrushes.Black;
            XBrush grayBrush = XBrushes.Gray;
            XBrush lightGrayBrush = new XSolidBrush(XColor.FromArgb(245, 245, 245));
            XBrush lightPinkBrush = new XSolidBrush(XColor.FromArgb(255, 240, 245));

            double y = 50;
            double margin = 50;
            double pageWidth = page.Width.Point;

            bool isEnglish = language == "EN";

            string slogan = isEnglish ? "Plan your events in one place" : "Planiraj svoje dogadjaje na jednom mjestu";
            string eventInfo = isEnglish ? "Event Information" : "Informacije o dogadjaju";
            string dateLabel = isEnglish ? "Date" : "Datum";
            string timeLabel = isEnglish ? "Time" : "Vrijeme";
            string locationLabel = isEnglish ? "Location" : "Lokacija";
            string categoryLabel = isEnglish ? "Category" : "Kategorija";
            string organizerLabel = isEnglish ? "Organizer" : "Organizator";
            string inviteTitle = isEnglish ? "You're Invited!" : "Pozivamo Vas!";
            string inviteText = isEnglish ? $"Join us at the event \"{dogadaj.Naziv}\"" : $"Pridruzite nam se na dogadjaju \"{dogadaj.Naziv}\"";
            string generatedText = isEnglish ? "Generated via PlanIt application" : "Generirano putem PlanIt aplikacije";

            if (File.Exists(_logoPath))
            {
                try
                {
                    XImage logo = XImage.FromFile(_logoPath);
                    gfx.DrawImage(logo, margin, y, 50, 50);
                }
                catch
                {
                    gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(60, 60, 60)), margin, y, 50, 50);
                }
            }
            else
            {
                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(60, 60, 60)), margin, y, 50, 50);
            }

            gfx.DrawString("PlanIt", titleFont, blackBrush, margin + 65, y + 30);
            gfx.DrawString(slogan, smallFont, grayBrush, margin + 65, y + 48);
            y += 80;

            gfx.DrawLine(XPens.LightGray, margin, y, pageWidth - margin, y);
            y += 30;

            gfx.DrawString(dogadaj.Naziv ?? (isEnglish ? "Event" : "Dogadjaj"), titleFont, pinkBrush, margin, y);
            y += 50;

            double boxWidth = pageWidth - (margin * 2);
            double boxHeight = 180;
            gfx.DrawRectangle(lightGrayBrush, margin, y, boxWidth, boxHeight);

            double boxMargin = 20;
            double col1X = margin + boxMargin;
            double col2X = margin + boxWidth / 2;

            gfx.DrawString(eventInfo, headerFont, blackBrush, col1X, y + 25);

            double row1Y = y + 55;
            double row2Y = y + 100;
            double row3Y = y + 145;

            gfx.DrawString(dateLabel, smallFont, grayBrush, col1X, row1Y);
            gfx.DrawString(dogadaj.Datum.ToString("dd.MM.yyyy."), normalFont, blackBrush, col1X, row1Y + 18);

            gfx.DrawString(timeLabel, smallFont, grayBrush, col2X, row1Y);
            gfx.DrawString(dogadaj.Vrijeme.ToString("HH:mm") + " h", normalFont, blackBrush, col2X, row1Y + 18);

            gfx.DrawString(locationLabel, smallFont, grayBrush, col1X, row2Y);
            gfx.DrawString(dogadaj.Lokacija ?? "-", normalFont, blackBrush, col1X, row2Y + 18);

            gfx.DrawString(categoryLabel, smallFont, grayBrush, col2X, row2Y);
            gfx.DrawString(dogadaj.Kategorija ?? "-", normalFont, blackBrush, col2X, row2Y + 18);

            gfx.DrawString(organizerLabel, smallFont, grayBrush, col1X, row3Y);
            gfx.DrawString(organizerName ?? "-", normalFont, blackBrush, col1X, row3Y + 18);

            y += boxHeight + 30;

            double inviteBoxHeight = 80;
            gfx.DrawRectangle(lightPinkBrush, margin, y, boxWidth, inviteBoxHeight);

            XFont inviteTitleFont = new XFont("Verdana", 18);
            gfx.DrawString(inviteTitle, inviteTitleFont, pinkBrush,
                new XRect(margin, y + 15, boxWidth, 30), XStringFormats.TopCenter);

            gfx.DrawString(inviteText, smallFont, blackBrush,
                new XRect(margin, y + 40, boxWidth, 20), XStringFormats.TopCenter);

            string dateLocationText = isEnglish
                ? $"Date: {dogadaj.Datum:dd.MM.yyyy.} at {dogadaj.Vrijeme:HH:mm} h | Location: {dogadaj.Lokacija}"
                : $"Datum: {dogadaj.Datum:dd.MM.yyyy.} u {dogadaj.Vrijeme:HH:mm} h | Lokacija: {dogadaj.Lokacija}";

            gfx.DrawString(dateLocationText, smallFont, grayBrush,
                new XRect(margin, y + 58, boxWidth, 20), XStringFormats.TopCenter);

            gfx.DrawLine(XPens.LightGray, margin, page.Height - 60, pageWidth - margin, page.Height - 60);
            gfx.DrawString($"{generatedText} | {DateTime.Now:dd.MM.yyyy. HH:mm}", smallFont, grayBrush,
                new XRect(0, page.Height - 45, pageWidth, 20), XStringFormats.TopCenter);

            string fileName = $"PlanIt_{dogadaj.Dogadaj_id}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            string filePath = Path.Combine(_outputFolder, fileName);

            document.Save(filePath);

            return filePath;
        }
    }
}