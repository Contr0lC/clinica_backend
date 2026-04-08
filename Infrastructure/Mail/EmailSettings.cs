namespace Infrastructure.Mail
{
    public class EmailSettings
    {
        public string EMAIL { get; set; } = "";
        public string PASSWORD { get; set; } = "";
        public string HOST { get; set; } = "";
        public int PORT { get; set; } = 587;
        public string BCC_AUDITORIA { get; set; } = "";
    }
}
