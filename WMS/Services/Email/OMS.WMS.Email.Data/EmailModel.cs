namespace OMS.WMS.Email.Data
{
    public class EmailModel
    {
        public string[] ToRecipients { get; set; }
        public string[] CCRecipients { get; set; }
        public string FromEmail { get; set; }
        public string Body { get; set; }
        public string Subject { get; set; } 
        public string[] Attachments { get; set; }
        public string Template { get; set; }
    }
}