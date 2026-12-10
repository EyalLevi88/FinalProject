namespace ConsolClientApp.Model
{
    public abstract class BaseEntity
    {
        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public BaseEntity(int id)
        {
            Id = id;
        }
    }
}
