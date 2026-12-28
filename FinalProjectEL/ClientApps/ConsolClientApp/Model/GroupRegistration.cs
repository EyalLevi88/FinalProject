using System;

namespace ConsolClientApp.Model
{
    public class GroupRegistration : BaseEntity
    {
        public Trainee Trainee { get; set; }
        public TrainingGroup Group { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Status { get; set; } // "Active", "Cancelled", "Waiting"

        public GroupRegistration(int id, Trainee trainee, TrainingGroup group, DateTime registrationDate, string status)
            : base(id)
        {
            Trainee = trainee;
            Group = group;
            RegistrationDate = registrationDate;
            Status = status;
        }
    }
}
