using System;
using System.Collections.Generic;

namespace ConsolClientApp.Model
{
    public class Coach : User
    {
        public int ExperienceYears { get; set; }
        public string Bio { get; set; }
        public List<TrainingGroup> ManagedGroups { get; set; } = new List<TrainingGroup>();
        public Coach(int id, string firstName, string lastName, string email, string password, string phoneNumber, string city, Area area, DateTime birthDate, int experienceYears, string bio)
            : base(id, firstName, lastName, email, password, phoneNumber, city, area, birthDate)
        {
            ExperienceYears = experienceYears;
            Bio = bio;
        }
    }
}
