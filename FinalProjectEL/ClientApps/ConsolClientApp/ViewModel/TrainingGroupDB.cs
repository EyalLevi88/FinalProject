using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class TrainingGroupDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new TrainingGroup(0, null, "", "", null, "", "", 0, 0, 0, null, true);
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            TrainingGroup group = entity as TrainingGroup;
            group.Id = (int)reader["Id"];
            group.GroupName = reader["GroupName"].ToString();
            group.Description = reader["Description"].ToString();
            group.City = reader["City"].ToString();
            group.Place = reader["Place"].ToString();
            group.Price = (decimal)reader["Price"];
            group.MinAge = (int)reader["MinAge"];
            group.MaxAge = (int)reader["MaxAge"];
            group.IsActive = (bool)reader["IsActive"];

            group.Coach = new CoachDB().SelectById((int)reader["CoachId"]);
            group.Area = new AreaDB().SelectById((int)reader["AreaId"]);
            group.Target = new FitnessLevelDB().SelectById((int)reader["TargetId"]);

            return group;
        }

        public List<TrainingGroup> SelectAll()
        {
            command.CommandText = "SELECT * FROM TrainingGroups WHERE IsActive = 1";
            return base.Select().Cast<TrainingGroup>().ToList();
        }

        public TrainingGroup SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM TrainingGroups WHERE Id = {id}";
            List<TrainingGroup> list = base.Select().Cast<TrainingGroup>().ToList();
            if (list.Count > 0)
            {
                return list[0];
            }
            else
            {
                return null;
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand add)
        {
            TrainingGroup g = entity as TrainingGroup;
            add.CommandText = @"INSERT INTO TrainingGroups (CoachId, GroupName, Description, AreaId, City, Place, Price, MinAge, MaxAge, TargetId, IsActive)
                                VALUES (@CoachId, @GroupName, @Description, @AreaId, @City, @Place, @Price, @MinAge, @MaxAge, @TargetId, @IsActive)";
            add.Parameters.AddWithValue("@CoachId", g.Coach.Id);
            add.Parameters.AddWithValue("@GroupName", g.GroupName);
            add.Parameters.AddWithValue("@Description", g.Description);
            add.Parameters.AddWithValue("@AreaId", g.Area.Id);
            add.Parameters.AddWithValue("@City", g.City);
            add.Parameters.AddWithValue("@Place", g.Place);
            add.Parameters.AddWithValue("@Price", g.Price);
            add.Parameters.AddWithValue("@MinAge", g.MinAge);
            add.Parameters.AddWithValue("@MaxAge", g.MaxAge);
            add.Parameters.AddWithValue("@TargetId", g.Target.Id);
            add.Parameters.AddWithValue("@IsActive", g.IsActive);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainingGroup g = entity as TrainingGroup;
            cmd.CommandText = @"UPDATE TrainingGroups 
                                SET CoachId = @CoachId, GroupName = @GroupName, Description = @Description, 
                                    AreaId = @AreaId, City = @City, Place = @Place, Price = @Price, 
                                    MinAge = @MinAge, MaxAge = @MaxAge, TargetId = @TargetId, IsActive = @IsActive 
                                WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@CoachId", g.Coach.Id);
            cmd.Parameters.AddWithValue("@GroupName", g.GroupName);
            cmd.Parameters.AddWithValue("@Description", g.Description);
            cmd.Parameters.AddWithValue("@AreaId", g.Area.Id);
            cmd.Parameters.AddWithValue("@City", g.City);
            cmd.Parameters.AddWithValue("@Place", g.Place);
            cmd.Parameters.AddWithValue("@Price", g.Price);
            cmd.Parameters.AddWithValue("@MinAge", g.MinAge);
            cmd.Parameters.AddWithValue("@MaxAge", g.MaxAge);
            cmd.Parameters.AddWithValue("@TargetId", g.Target.Id);
            cmd.Parameters.AddWithValue("@IsActive", g.IsActive);
            cmd.Parameters.AddWithValue("@Id", g.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainingGroup g = entity as TrainingGroup;
            cmd.CommandText = "DELETE FROM TrainingGroups WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", g.Id);
        }
    }
}
