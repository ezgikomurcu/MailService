namespace MailService.Models
{
    public class MailRequest
    {

        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Subject {  get; set; }
        public string Content {  get; set; }
    
    }
}
