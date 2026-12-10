using System;
using System.Collections.Generic;

namespace ConsolClientApp.Model
{
    public class Trainee : User
    {
        public FitnessLevel Level { get; set; }
        public TargetUnit Target { get; set; }
        public bool HasExperience { get; set; }

        public List<GroupRegistration> Registrations { get; set; } = new List<GroupRegistration>();
        public List<Notification> Notifications { get; set; } = new List<Notification>();
        public Trainee(int id, string firstName, string lastName, string email, string password, string phoneNumber, string city, Area area, DateTime birthDate, FitnessLevel level, TargetUnit target, bool hasExperience) : base(id, firstName, lastName, email, password, phoneNumber, city, area, birthDate)
        {
            Level = level;
            Target = target;
            HasExperience = hasExperience;
        }
    }
}
