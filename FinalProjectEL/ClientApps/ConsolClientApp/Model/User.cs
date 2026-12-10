using System;

namespace ConsolClientApp.Model
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public Area Area { get; set; }
        public DateTime BirthDate { get; set; }
        public User(int id, string firstName, string lastName, string email, string password, string phoneNumber, string city, Area area, DateTime birthDate) : base(id)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Password = password;
            PhoneNumber = phoneNumber;
            City = city;
            Area = area;
            BirthDate = birthDate;
        }
        public string FullName => $"{FirstName} {LastName}";
        public int Age
        {
            get
            {
                int age = 2027 - BirthDate.Year;
                return age;
            }
        }
    }
}
