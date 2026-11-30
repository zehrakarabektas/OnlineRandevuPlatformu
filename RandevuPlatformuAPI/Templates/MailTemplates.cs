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

      public static (string Subject, string Body) AppointmentCanceled(Appointment appointment, string bookingUrl)
      {
        // 1) Randevudan bilgileri al
        string businessName = appointment.Business.Name;
        string? serviceName = appointment.Service?.Name;
        string? staffName   = appointment.Staff?.FullName;
        DateTime startAt = appointment.StartAt.ToLocal(appointment.Business.TimeZone);
    
        string dayNum     = startAt.Day.ToString();
        string monthShort = startAt.ToString("MMM").ToUpper();
        string weekday    = startAt.ToString("dddd");
        string time       = startAt.ToString("HH:mm");
    
        // 3) Konu satırı
        string subject = $"{businessName} - Randevunuz iptal edildi";
    
        // 4) Detay satırları
        string details = "";
        if (!string.IsNullOrWhiteSpace(serviceName)) details += DetailRow("Hizmet", serviceName);
        if (!string.IsNullOrWhiteSpace(staffName))   details += DetailRow("Çalışan", staffName);
      
          // 5) Mailin HTML'i
        string body = $@"
        <html>
        <body style='margin:0; padding:0; background:#f3efe4; font-family:-apple-system,Segoe UI,Helvetica,Arial,sans-serif;'>
          <table width='100%' cellpadding='0' cellspacing='0' style='background:#f3efe4; padding:32px 12px;'>
            <tr><td align='center'>
              <table width='560' cellpadding='0' cellspacing='0' style='max-width:560px; width:100%; background:#ffffff; border-radius:16px; overflow:hidden;'>
        
                <tr>
                  <td style='background:#0e0e10; padding:28px 32px 24px 32px;'>
                    <span style='display:inline-block; background:#3f3f46; color:#e4e4e7; font-size:11px; font-weight:bold; letter-spacing:1.5px; padding:5px 10px; border-radius:999px;'>İPTAL</span>
                    <div style='color:#ffffff; font-size:24px; font-weight:bold; line-height:30px; margin-top:14px;'>Randevunuz iptal edildi</div>
                    <div style='color:#a1a1aa; font-size:15px; margin-top:4px;'>{E(businessName)}</div>
                  </td>
                </tr>
        
                <tr>
                  <td style='background:#0e0e10; padding:0 32px 28px 32px;'>
                    <table width='100%' cellpadding='0' cellspacing='0' style='background:#ffffff; border-radius:12px;'>
                      <tr>
                        <td width='96' style='background:#e4e4e7; border-radius:12px 0 0 12px; padding:16px 0; text-align:center;'>
                          <div style='color:#71717a; font-size:34px; font-weight:bold; line-height:36px; text-decoration:line-through;'>{E(dayNum)}</div>
                          <div style='color:#71717a; font-size:11px; font-weight:bold; letter-spacing:2px; margin-top:4px;'>{E(monthShort)}</div>
                        </td>
                        <td width='1' style='border-left:2px dashed #e4e4e7;'></td>
                        <td style='padding:16px 20px;'>
                          <div style='color:#a1a1aa; font-size:13px;'>{E(weekday)}</div>
                          <div style='color:#a1a1aa; font-size:30px; font-weight:bold; line-height:36px; text-decoration:line-through;'>{E(time)}</div>
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
        
                <tr>
                  <td style='padding:28px 32px 8px 32px; color:#3f3f46; font-size:15px; line-height:22px;'>
                    Merhaba,<br/>
                    Aşağıdaki randevunuz iptal edilmiştir. Bu saat artık sizin için ayrılmış değil.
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
                    <a href='{bookingUrl}' style='display:inline-block; background:#0e0e10; color:#d9f99d; text-decoration:none;
                       padding:14px 32px; border-radius:10px; font-weight:bold; font-size:15px;'>Yeni Randevu Al</a>
                  </td>
                </tr>
        
                <tr>
                  <td style='padding:0 32px 28px 32px; color:#71717a; font-size:13px; line-height:20px; text-align:center;'>
                    Bu iptali siz yapmadıysanız işletmeyle iletişime geçebilirsiniz.
                  </td>
                </tr>
        
                <tr>
                  <td style='background:#f3efe4; padding:16px 32px; text-align:center; color:#a1a1aa; font-size:12px;'>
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
        public static (string Subject, string Body) AppointmentReminder(Appointment appointment, string url)
        {
            // Bilgileri randevudan çek
            string businessName = appointment.Business.Name;
            string cancelToken = appointment.CancelToken.ToString();
            DateTime startAt = appointment.StartAt.ToLocal(appointment.Business.TimeZone);
            string? serviceName = appointment.Service?.Name;
            string? staffName = appointment.Staff?.FullName;
            string? address = appointment.Business.Address;

            string dayNum= startAt.Day.ToString();                 
            string monthShort= startAt.ToString("MMM").ToUpper();  
            string weekday=startAt.ToString("dddd");            
            string time=startAt.ToString("HH:mm");


            string subject = $"Hatırlatma: {businessName} randevunuz {startAt.ToString("dd MMMM HH:mm")}";

            string details = "";
            if (!string.IsNullOrWhiteSpace(serviceName)) details += DetailRow("Hizmet", serviceName);
            if (!string.IsNullOrWhiteSpace(staffName)) details += DetailRow("Çalışan", staffName);
            if (!string.IsNullOrWhiteSpace(address)) details += DetailRow("Adres", address);
            details += DetailRow("Randevu No", cancelToken);

            string body = $@"
              <html>
              <body style='margin:0; padding:0; background:#f3efe4; font-family:-apple-system,Segoe UI,Helvetica,Arial,sans-serif;'>
                <table width='100%' cellpadding='0' cellspacing='0' style='background:#f3efe4; padding:32px 12px;'>
                  <tr><td align='center'>
                    <table width='560' cellpadding='0' cellspacing='0' style='max-width:560px; width:100%; background:#ffffff; border-radius:16px; overflow:hidden;'>
              
                      <tr>
                        <td style='background:#0e0e10; padding:28px 32px 24px 32px;'>
                          <span style='display:inline-block; background:#d9f99d; color:#0e0e10; font-size:11px; font-weight:bold; letter-spacing:1.5px; padding:5px 10px; border-radius:999px;'>HATIRLATMA</span>
                          <div style='color:#ffffff; font-size:24px; font-weight:bold; line-height:30px; margin-top:14px;'>Randevunuz yaklaşıyor</div>
                          <div style='color:#a1a1aa; font-size:15px; margin-top:4px;'>{E(businessName)}</div>
                        </td>
                      </tr>
              
                      <tr>
                        <td style='background:#0e0e10; padding:0 32px 28px 32px;'>
                          <table width='100%' cellpadding='0' cellspacing='0' style='background:#ffffff; border-radius:12px;'>
                            <tr>
                              <td width='96' style='background:#d9f99d; border-radius:12px 0 0 12px; padding:16px 0; text-align:center;'>
                                <div style='color:#0e0e10; font-size:34px; font-weight:bold; line-height:36px;'>{E(dayNum)}</div>
                                <div style='color:#0e0e10; font-size:11px; font-weight:bold; letter-spacing:2px; margin-top:4px;'>{E(monthShort)}</div>
                              </td>
                              <td width='1' style='border-left:2px dashed #e4e4e7;'></td>
                              <td style='padding:16px 20px;'>
                                <div style='color:#71717a; font-size:13px;'>{E(weekday)}</div>
                                <div style='color:#0e0e10; font-size:30px; font-weight:bold; line-height:36px;'>{E(time)}</div>
                              </td>
                            </tr>
                          </table>
                        </td>
                      </tr>
              
                      <tr>
                        <td style='padding:28px 32px 8px 32px; color:#3f3f46; font-size:15px; line-height:22px;'>
                          Merhaba,<br/>
                          Yaklaşan randevunuzu hatırlatmak isteriz. Detaylar aşağıda:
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
                          <a href='{url}/randevu/' style='display:inline-block; background:#0e0e10; color:#d9f99d; text-decoration:none;
                             padding:14px 32px; border-radius:10px; font-weight:bold; font-size:15px;'>Randevumu Görüntüle</a>
                        </td>
                      </tr>
              
                      <tr>
                        <td style='padding:0 32px 28px 32px; color:#71717a; font-size:13px; line-height:20px; text-align:center;'>
                          Gelemeyecekseniz yukarıdaki butondan randevunuzu iptal edebilirsiniz.
                        </td>
                      </tr>
              
                      <tr>
                        <td style='background:#f3efe4; padding:16px 32px; text-align:center; color:#a1a1aa; font-size:12px;'>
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
