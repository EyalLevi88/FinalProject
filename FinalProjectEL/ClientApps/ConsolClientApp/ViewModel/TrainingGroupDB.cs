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
            group.Description = reader["Description"] == System.DBNull.Value ? "" : reader["Description"].ToString();
            group.City = reader["City"].ToString();
            group.Place = reader["Place"].ToString();
            group.Price = (decimal)reader["Price"];
            group.MinAge = (int)reader["MinAge"];
            group.MaxAge = (int)reader["MaxAge"];
            group.IsActive = (bool)reader["IsActive"];

            group.Coach = new CoachDB().SelectById((int)reader["CoachId"]);
            group.Area = new AreaDB().SelectById((int)reader["AreaId"]);
            group.Target = new TargetUnitDB().SelectById((int)reader["TargetId"]);

            return group;
        }

        public List<TrainingGroup> SelectAll()
        {
            command.CommandText = "SELECT * FROM TrainingGroups WHERE IsActive = 1";
            command.Parameters.Clear();
            return base.Select().Cast<TrainingGroup>().ToList();
        }

        public List<TrainingGroup> SelectByCoachId(int coachId)
        {
            command.CommandText = "SELECT * FROM TrainingGroups WHERE CoachId = @CoachId";
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@CoachId", coachId);
            return base.Select().Cast<TrainingGroup>().ToList();
        }

        public TrainingGroup SelectById(int id)
        {
            command.CommandText = "SELECT * FROM TrainingGroups WHERE Id = @Id";
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@Id", id);
            return base.Select().Cast<TrainingGroup>().FirstOrDefault();
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainingGroup g = entity as TrainingGroup;
            cmd.CommandText = @"INSERT INTO TrainingGroups (CoachId, GroupName, Description, AreaId, City, Place, Price, MinAge, MaxAge, TargetId, IsActive)
                                VALUES (@CoachId, @GroupName, @Description, @AreaId, @City, @Place, @Price, @MinAge, @MaxAge, @TargetId, @IsActive)";
            cmd.Parameters.AddWithValue("@CoachId", g.Coach.Id);
            cmd.Parameters.AddWithValue("@GroupName", g.GroupName);
            cmd.Parameters.AddWithValue("@Description", (object)g.Description ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@AreaId", g.Area.Id);
            cmd.Parameters.AddWithValue("@City", g.City);
            cmd.Parameters.AddWithValue("@Place", g.Place);
            cmd.Parameters.AddWithValue("@Price", g.Price);
            cmd.Parameters.AddWithValue("@MinAge", g.MinAge);
            cmd.Parameters.AddWithValue("@MaxAge", g.MaxAge);
            cmd.Parameters.AddWithValue("@TargetId", g.Target.Id);
            cmd.Parameters.AddWithValue("@IsActive", g.IsActive);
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
            cmd.Parameters.AddWithValue("@Description", (object)g.Description ?? System.DBNull.Value);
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
