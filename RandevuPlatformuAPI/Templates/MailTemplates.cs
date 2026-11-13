using System.Net;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Templates
{
    public static class MailTemplates
    {
        private static string Layout(string title, string content, string? buttonText = null, string? buttonUrl = null)
        {
            string button = buttonUrl == null ? "" : $@"
                <p style='text-align:center; margin-top:24px;'>
                    <a href='{buttonUrl}' style='background:#430202; color:#ffffff; padding:12px 24px;
                       text-decoration:none; border-radius:6px; font-weight:bold;'>{buttonText}</a>
                </p>";

            return $@"
            <html>
              <body style='font-family:Arial,sans-serif;'>
                <h3 style='text-align:center;'>{title}</h3>
                <p style='text-align:center;'>{content}</p>
                {button}
              </body>
            </html>";
        }
        private static string E(string text) => WebUtility.HtmlEncode(text);
        private static string DetailRow(string label, string value) => $@"
            <tr>
              <td style='padding:10px 0; color:#888888; border-bottom:1px solid #f0f0f0; width:110px;'>{label}</td>
              <td style='padding:10px 0; color:#222222; border-bottom:1px solid #f0f0f0; font-weight:bold;'>{E(value)}</td>
            </tr>";


        public static (string Subject, string Body) UserCreated(string password, string businessName)
        {
            string subject = "Kullanıcı oluşturma";

            string body = Layout(
                "Kullanıcı Açma İşlemi",
                $"Online Randevu Platformu sitesinde {E(businessName)} şirketiniz tarafından kullanıcı girişiniz oluşturuldu.<br/><br/>" +
                $"<span style='font-size:24px; color:#430202; font-weight:bold;'>Şifreniz: {E(password)}</span>");

            return (subject, body);
        }

        public static (string Subject, string Body) AppointmentApprove(string businessName, string cancelToken, string url)
        {
            string subject = $"{businessName} - Randevunuz oluşturuldu";

            string body = Layout(
                $"{E(businessName)} İşletme Randevu İşlemi",
                $"Online Randevu Platformu sitesinde {E(businessName)} işletmesinden oluşturulan " +
                $"<b>{E(cancelToken)}</b> numaralı randevunuz başarılı şekilde oluşturuldu. " +
                "Web sitesi üzerinden randevu numaranızla iptal/güncelleme işlemleri gerçekleştirebilirsiniz.",
                "Sayfaya Git", url);

            return (subject, body);
        }

        public static (string Subject, string Body) AppointmentCanceled(string businessName, string cancelToken)
        {
            string subject = $"{businessName} - Randevunuz iptal edildi";

            string body = Layout(
                "Randevu İptali",
                $"{E(businessName)} işletmesinden oluşturduğunuz <b>{E(cancelToken)}</b> numaralı randevunuz iptal edilmiştir.");

            return (subject, body);
        }
        public static (string Subject, string Body) AppointmentReminder(Appointment appointment, string url)
        {
            // Bilgileri randevudan çek
            string businessName = appointment.Business.Name;
            string cancelToken = appointment.CancelToken.ToString();
            DateTime startAt = appointment.StartAt;
            string? serviceName = appointment.Service?.Name;
            string? staffName = appointment.Staff?.FullName;
            string? address = appointment.Business.Address;

            string subject = $"Hatırlatma: {businessName} randevunuz {startAt.ToString("dd MMMM HH:mm")}";

            string details = "";
            if (!string.IsNullOrWhiteSpace(serviceName)) details += DetailRow("Hizmet", serviceName);
            if (!string.IsNullOrWhiteSpace(staffName)) details += DetailRow("Çalışan", staffName);
            if (!string.IsNullOrWhiteSpace(address)) details += DetailRow("Adres", address);
            details += DetailRow("Randevu No", cancelToken);

            string body = $@"
            <html>
            <body style='margin:0; padding:0; background:#f4f4f5; font-family:Arial,Helvetica,sans-serif;'>
              <table width='100%' cellpadding='0' cellspacing='0' style='background:#f4f4f5; padding:32px 12px;'>
                <tr><td align='center'>
                  <table width='560' cellpadding='0' cellspacing='0' style='max-width:560px; width:100%; background:#ffffff; border-radius:12px; overflow:hidden;'>
            
                    <tr>
                      <td style='background:#430202; padding:28px 32px; text-align:center;'>
                        <div style='color:#f3d9d9; font-size:12px; letter-spacing:2px; font-weight:bold;'>RANDEVUNUZ YAKLAŞIYOR</div>
                        <div style='color:#ffffff; font-size:22px; font-weight:bold; margin-top:6px;'>{E(businessName)}</div>
                      </td>
                    </tr>
            
                    <tr>
                      <td style='padding:28px 32px 8px 32px; color:#333333; font-size:15px; line-height:22px;'>
                        Merhaba,<br/>
                        Yaklaşan randevunuzu hatırlatmak isteriz. Detaylar aşağıda:
                      </td>
                    </tr>
            
                    <tr>
                      <td style='padding:16px 32px;'>
                        <table cellpadding='0' cellspacing='0' style='width:100%; background:#faf5f5; border:1px solid #ecdcdc; border-radius:10px;'>
                          <tr>
                            <td width='96' style='padding:16px; text-align:center;'>
                              <div style='background:#430202; color:#ffffff; border-radius:8px; padding:10px 0;'>
                                <div style='font-size:30px; font-weight:bold; line-height:32px;'>gun</div>
                                <div style='font-size:11px; letter-spacing:1px;'>ay</div>
                              </div>
                            </td>
                            <td style='padding:16px 16px 16px 0;'>
                              <div style='color:#888888; font-size:13px;'>haftaGunu</div>
                              <div style='color:#430202; font-size:28px; font-weight:bold;'>saat</div>
                            </td>
                          </tr>
                        </table>
                      </td>
                    </tr>
            
                    <tr>
                      <td style='padding:8px 32px;'>
                        <table cellpadding='0' cellspacing='0' style='width:100%; font-size:14px;'>
                          {details}
                        </table>
                      </td>
                    </tr>
            
                    <tr>
                      <td style='padding:24px 32px; text-align:center;'>
                        <a href='{url}' style='display:inline-block; background:#430202; color:#ffffff; text-decoration:none;
                           padding:14px 32px; border-radius:8px; font-weight:bold; font-size:15px;'>Randevumu Görüntüle</a>
                      </td>
                    </tr>
            
                    <tr>
                      <td style='padding:0 32px 28px 32px; color:#777777; font-size:13px; line-height:20px; text-align:center;'>
                        İptal veya değişiklik yapmak isterseniz randevu numaranızla web sitemiz üzerinden işlem yapabilirsiniz.
                      </td>
                    </tr>
            
                    <tr>
                      <td style='background:#fafafa; border-top:1px solid #eeeeee; padding:16px 32px; text-align:center; color:#aaaaaa; font-size:12px;'>
                        Online Randevu Platformu<br/>Bu e-posta otomatik olarak gönderilmiştir, lütfen yanıtlamayınız.
                      </td>
                    </tr>
            
                  </table>
                </td></tr>
              </table>
            </body>
            </html>";
            
            return (subject, body);
        }
    }
}
