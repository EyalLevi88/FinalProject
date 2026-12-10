namespace ConsolClientApp.Model
{
    public class Area : BaseEntity
    {
        public string AreaName { get; set; }
        public Area(int id, string areaName) : base(id)
        {
            AreaName = areaName;
        }

        public override string ToString()
        {
            return AreaName;
        }
    }
}
