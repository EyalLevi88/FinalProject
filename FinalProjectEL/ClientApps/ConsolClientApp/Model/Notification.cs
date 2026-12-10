using System;

namespace ConsolClientApp.Model
{
    public class Notification : BaseEntity
    {
        public Trainee Trainee { get; set; }
        public TrainingGroup Group { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
        public Notification(int id, Trainee trainee, TrainingGroup group, string title, string message, DateTime createdAt, bool isRead) : base(id)
        {
            Trainee = trainee;
            Group = group;
            Title = title;
            Message = message;
            CreatedAt = createdAt;
            IsRead = isRead;
        }
    }
}
