namespace ConsolClientApp.Model
{
    public class TargetUnit : BaseEntity
    {
        public string UnitName { get; set; }
        public int RequiredRank { get; set; }
        public TargetUnit(int id, string unitName, int requiredRank) : base(id)
        {
            UnitName = unitName;
            RequiredRank = requiredRank;
        }
        public override string ToString()
        {
            return UnitName;
        }
    }
}
