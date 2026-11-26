using System.Net;
using System.Net.Mail;
using System.Text;

namespace TRIOT.BLL;

/// <summary>
/// CẤU HÌNH GỬI EMAIL THÔNG BÁO (không bắt buộc).
/// Để trống thì app vẫn duyệt/từ chối bình thường, chỉ không gửi email.
/// Cách bật với Gmail:
///   1. Bật xác minh 2 bước cho tài khoản Gmail của cửa hàng.
///   2. Vào https://myaccount.google.com/apppasswords tạo "Mật khẩu ứng dụng" (16 ký tự).
///   3. Điền Account và AppPassword bên dưới.
/// </summary>
public static class MailConfig
{
    public static string Host = "smtp.gmail.com";
    public static int Port = 587;
    public static string Account = "";      // ví dụ: cuahang.triot@gmail.com
    public static string AppPassword = "";  // mật khẩu ứng dụng 16 ký tự (không phải mật khẩu Gmail)

    public static bool Enabled => !string.IsNullOrWhiteSpace(Account) && !string.IsNullOrWhiteSpace(AppPassword);
}

public static class MailService
{
    /// <summary>Trả về null nếu gửi thành công, ngược lại trả về nội dung lỗi/ghi chú.</summary>
    public static string Send(string to, string subject, string body)
    {
        if (!MailConfig.Enabled)
            return "Chưa cấu hình email gửi đi (xem MailConfig trong TRIOT.BLL/MailService.cs) nên chưa gửi thông báo.";
        if (string.IsNullOrWhiteSpace(to)) return "Tài khoản không có email nên chưa gửi thông báo.";
        try
        {
            using var smtp = new SmtpClient(MailConfig.Host, MailConfig.Port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(MailConfig.Account, MailConfig.AppPassword),
                Timeout = 10000
            };
            using var msg = new MailMessage(new MailAddress(MailConfig.Account, "TRIOT"), new MailAddress(to))
            {
                Subject = subject, Body = body,
                SubjectEncoding = Encoding.UTF8, BodyEncoding = Encoding.UTF8
            };
            smtp.Send(msg);
            return null;
        }
        catch (Exception ex) { return "Không gửi được email: " + ex.Message; }
    }
}
