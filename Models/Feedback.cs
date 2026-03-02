namespace EventHub.Models
{
    public class Feedback
    {
        public string Id { get; set; } = string.Empty;
        public string EventId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
        public int Rating { get; set; } // 1-5
    }
}
