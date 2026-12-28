namespace ConsolClientApp.Model
{
    public class TrainingGroup : BaseEntity
    {
        public Coach Coach { get; set; }
        public string GroupName { get; set; }
        public string Description { get; set; }
        public Area Area { get; set; }
        public string City { get; set; }
        public string Place { get; set; }
        public decimal Price { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public TargetUnit Target { get; set; }
        public bool IsActive { get; set; }

        public TrainingGroup(int id, Coach coach, string groupName, string description, Area area, string city, string place, decimal price, int minAge, int maxAge, TargetUnit target, bool isActive)
            : base(id)
        {
            Coach = coach;
            GroupName = groupName;
            Description = description;
            Area = area;
            City = city;
            Place = place;
            Price = price;
            MinAge = minAge;
            MaxAge = maxAge;
            Target = target;
            IsActive = isActive;
        }
    }
}
