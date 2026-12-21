using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
            if (list.Count > 0)
            {
                return list[0];
            }
            else
            {
                return null;
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            FitnessLevel level = entity as FitnessLevel;
            cmd.CommandText = "INSERT INTO FitnessLevels (LevelName, LevelRank) VALUES (@LevelName, @LevelRank)";
            cmd.Parameters.AddWithValue("@LevelName", level.LevelName);
            cmd.Parameters.AddWithValue("@LevelRank", level.LevelRank);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            FitnessLevel level = entity as FitnessLevel;
            cmd.CommandText = "UPDATE FitnessLevels SET LevelName = @LevelName, LevelRank = @LevelRank WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@LevelName", level.LevelName);
            cmd.Parameters.AddWithValue("@LevelRank", level.LevelRank);
            cmd.Parameters.AddWithValue("@Id", level.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            FitnessLevel level = entity as FitnessLevel;
            cmd.CommandText = "DELETE FROM FitnessLevels WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", level.Id);
        }
    }
}