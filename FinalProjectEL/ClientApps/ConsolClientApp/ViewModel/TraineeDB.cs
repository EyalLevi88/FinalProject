using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class TraineeDB : UserDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Trainee(0, "", "", "", "", "", "", null, DateTime.Now, null, null, false);
        }

        protected override BaseEntity CreateModel(BaseEntity entity) 
        {
            Trainee trainee = entity as Trainee;
            base.CreateModel(trainee);

            trainee.Level = new FitnessLevelDB().SelectById((int)reader["LevelId"]);
            trainee.Target = new TargetUnitDB().SelectById((int)reader["TargetId"]);
            trainee.HasExperience = (bool)reader["HasExperience"];
            return trainee;
        }

        public new List<Trainee> SelectAll()
        {
            command.CommandText = @"SELECT Users.*, Trainees.LevelId, Trainees.TargetId, Trainees.HasExperience 
                                    FROM Users INNER JOIN Trainees ON Users.Id = Trainees.UserId";
            return base.Select().Cast<Trainee>().ToList();
        }

        public override void Insert(BaseEntity entity)
        {
            Trainee trainee = entity as Trainee;
            if (trainee != null)
            {
                base.Insert(trainee); 
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, trainee)); 
            }
        }

        public override void Update(BaseEntity entity)
        {
            Trainee trainee = entity as Trainee;
            if (trainee != null)
            {
                base.Update(trainee); 
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, trainee)); 
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Trainee trainee = entity as Trainee;
            if (trainee != null)
            {
                deleted.Add(new ChangeEntity(this.CreateDeleteSQL, trainee)); 
                base.Delete(trainee); 
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Trainee t = entity as Trainee;
            cmd.CommandText = "INSERT INTO Trainees (UserId, LevelId, TargetId, HasExperience) VALUES (@UserId, @LevelId, @TargetId, @HasExperience)";
            cmd.Parameters.AddWithValue("@UserId", t.Id);
            cmd.Parameters.AddWithValue("@LevelId", t.Level.Id);
            cmd.Parameters.AddWithValue("@TargetId", t.Target.Id);
            cmd.Parameters.AddWithValue("@HasExperience", t.HasExperience);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Trainee t = entity as Trainee;
            cmd.CommandText = "UPDATE Trainees SET LevelId = @LevelId, TargetId = @TargetId, HasExperience = @HasExperience WHERE UserId = @UserId";
            cmd.Parameters.AddWithValue("@LevelId", t.Level.Id);
            cmd.Parameters.AddWithValue("@TargetId", t.Target.Id);
            cmd.Parameters.AddWithValue("@HasExperience", t.HasExperience);
            cmd.Parameters.AddWithValue("@UserId", t.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Trainee t = entity as Trainee;
            cmd.CommandText = "DELETE FROM Trainees WHERE UserId = @UserId";
            cmd.Parameters.AddWithValue("@UserId", t.Id);
        }
        public Trainee SelectById(int id)
        {
            command.CommandText = $@"SELECT Users.*, Trainees.LevelId, Trainees.TargetId, Trainees.HasExperience 
                             FROM Users INNER JOIN Trainees ON Users.Id = Trainees.UserId 
                             WHERE Users.Id = {id}";
            List<Trainee> list = base.Select().Cast<Trainee>().ToList();
            if (list.Count > 0)
            {
                return list[0];
            }
            else
            {
                return null;
            }
        }
    }
}
