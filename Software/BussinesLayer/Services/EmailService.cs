using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using EntitiesLayer;

namespace BussinesLayer.Services
{
    public class EmailService // Marija Bilić
    {
        private readonly string _senderEmail = "bilicmarija2004@gmail.com";
        private readonly string _appPassword = "bolennbdmoaqixvj";
        private readonly string _smtpHost = "smtp.gmail.com";
        private readonly int _smtpPort = 587;

        public async Task<bool> SendEventInvitationAsync(Dogadaj dogadaj, string organizerName, string[] recipients, string language = "HR")
        {
            try
            {
                bool isEnglish = language == "EN";

                string subject = isEnglish
                    ? $"You're invited: {dogadaj.Naziv}"
                    : $"Pozivnica: {dogadaj.Naziv}";

                string body = GenerateEmailBody(dogadaj, organizerName, isEnglish);

                using (var client = new SmtpClient(_smtpHost, _smtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(_senderEmail, _appPassword);

                    foreach (var recipient in recipients)
                    {
                        if (!string.IsNullOrWhiteSpace(recipient) && IsValidEmail(recipient.Trim()))
                        {
                            var message = new MailMessage(_senderEmail, recipient.Trim())
                            {
                                Subject = subject,
                                Body = body,
                                IsBodyHtml = true
                            };

                            await client.SendMailAsync(message);
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Email error: {ex.Message}");
                return false;
            }
        }

        private string GenerateEmailBody(Dogadaj dogadaj, string organizerName, bool isEnglish)
        {
            string dateLabel = isEnglish ? "Date" : "Datum";
            string timeLabel = isEnglish ? "Time" : "Vrijeme";
            string locationLabel = isEnglish ? "Location" : "Lokacija";
            string categoryLabel = isEnglish ? "Category" : "Kategorija";
            string organizerLabel = isEnglish ? "Organizer" : "Organizator";
            string inviteText = isEnglish ? "You're Invited!" : "Pozivamo Vas!";
            string joinText = isEnglish ? "Join us at this event" : "Pridružite nam se na ovom događaju";
            string footer = isEnglish ? "Sent via PlanIt application" : "Poslano putem PlanIt aplikacije";

            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: 'Segoe UI', Arial, sans-serif; background-color: #f5f5f5; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 15px; overflow: hidden; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
        .header {{ background-color: #3C3C3C; color: white; padding: 25px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; }}
        .header p {{ margin: 5px 0 0 0; opacity: 0.8; font-size: 12px; }}
        .invite-banner {{ background-color: #FF4081; color: white; padding: 20px; text-align: center; }}
        .invite-banner h2 {{ margin: 0; font-size: 24px; }}
        .content {{ padding: 30px; }}
        .event-name {{ color: #FF4081; font-size: 22px; font-weight: bold; margin-bottom: 20px; }}
        .info-box {{ background-color: #f8f8f8; border-radius: 10px; padding: 20px; margin: 20px 0; }}
        .info-row {{ display: flex; margin-bottom: 15px; }}
        .info-label {{ color: #888; font-size: 12px; width: 100px; }}
        .info-value {{ color: #3C3C3C; font-weight: bold; }}
        .footer {{ background-color: #f5f5f5; padding: 15px; text-align: center; font-size: 11px; color: #888; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📅 PlanIt</h1>
            <p>{(isEnglish ? "Plan your events in one place" : "Planiraj svoje događaje na jednom mjestu")}</p>
        </div>
        <div class='invite-banner'>
            <h2>{inviteText}</h2>
            <p>{joinText}</p>
        </div>
        <div class='content'>
            <div class='event-name'>{dogadaj.Naziv}</div>
            <div class='info-box'>
                <table style='width: 100%;'>
                    <tr>
                        <td style='padding: 10px 0;'>
                            <span style='color: #888; font-size: 12px;'>{dateLabel}</span><br>
                            <strong>{dogadaj.Datum:dd.MM.yyyy.}</strong>
                        </td>
                        <td style='padding: 10px 0;'>
                            <span style='color: #888; font-size: 12px;'>{timeLabel}</span><br>
                            <strong>{dogadaj.Vrijeme:HH:mm} h</strong>
                        </td>
                    </tr>
                    <tr>
                        <td style='padding: 10px 0;'>
                            <span style='color: #888; font-size: 12px;'>{locationLabel}</span><br>
                            <strong>{dogadaj.Lokacija ?? "-"}</strong>
                        </td>
                        <td style='padding: 10px 0;'>
                            <span style='color: #888; font-size: 12px;'>{categoryLabel}</span><br>
                            <strong>{dogadaj.Kategorija ?? "-"}</strong>
                        </td>
                    </tr>
                    <tr>
                        <td colspan='2' style='padding: 10px 0;'>
                            <span style='color: #888; font-size: 12px;'>{organizerLabel}</span><br>
                            <strong>{organizerName}</strong>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class='footer'>
            {footer} • {DateTime.Now:dd.MM.yyyy.}
        </div>
    </div>
</body>
</html>";
        }

        public bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}