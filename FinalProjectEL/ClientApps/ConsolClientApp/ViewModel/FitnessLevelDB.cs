using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class FitnessLevelDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new FitnessLevel(0, "", 0);
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            FitnessLevel level = entity as FitnessLevel;
            level.Id = (int)reader["Id"];
            level.LevelName = reader["LevelName"].ToString();
            level.LevelRank = (int)reader["LevelRank"];
            return level;
        }

        public List<FitnessLevel> SelectAll()
        {
            command.CommandText = "SELECT * FROM FitnessLevels";
            return base.Select().Cast<FitnessLevel>().ToList();
        }

        public FitnessLevel SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM FitnessLevels WHERE Id = {id}";
            List<FitnessLevel> list = base.Select().Cast<FitnessLevel>().ToList();
            return list.Count > 0 ? list[0] : null;
        }

        public int Insert(FitnessLevel level)
        {
            string sqlStr = $"INSERT INTO FitnessLevels (LevelName, LevelRank) VALUES (N'{level.LevelName}', {level.LevelRank})";
            return base.SaveChanges(sqlStr);
        }

        public int Update(FitnessLevel level)
        {
            string sqlStr = $"UPDATE FitnessLevels SET LevelName = N'{level.LevelName}', LevelRank = {level.LevelRank} WHERE Id = {level.Id}";
            return base.SaveChanges(sqlStr);
        }

        public int Delete(FitnessLevel level)
        {
            string sqlStr = $"DELETE FROM FitnessLevels WHERE Id = {level.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
