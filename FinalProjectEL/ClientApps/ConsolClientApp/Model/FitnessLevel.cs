namespace ConsolClientApp.Model
{
    public class FitnessLevel : BaseEntity
    {
        public string LevelName { get; set; }
        public int LevelRank { get; set; }
        //1=מתחיל
        //2=בינוני
        //3=מתקדם
        public FitnessLevel(int id, string levelName, int levelRank) : base(id)
        {
            LevelName = levelName;
            LevelRank = levelRank;
        }
        public override string ToString()
        {
            return LevelName;
        }
    }
}
