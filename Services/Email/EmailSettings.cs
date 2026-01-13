namespace ResignationAPI.Services.Email
{
    public class EmailSettings
    {
        public string FromName { get; set; } = "MSI Resignation Portal";
        public string FromEmail { get; set; } = "no-reply@msi.local";
        public string HrMailbox { get; set; } = "hr@msi.local";

        public SmtpSettings Smtp { get; set; } = new();
    }

    public class SmtpSettings
    {
        public string Host { get; set; } = "";
        public int Port { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
