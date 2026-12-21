using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class CoachDB : UserDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Coach(0, "", "", "", "", "", "", null, DateTime.Now, 0, "");
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Coach coach = entity as Coach;
            base.CreateModel(coach);

            coach.ExperienceYears = (int)reader["ExperienceYears"];
            coach.Bio = reader["Bio"].ToString();
            return coach;
        }

        public new List<Coach> SelectAll()
        {
            command.CommandText = @"SELECT Users.*, Coaches.ExperienceYears, Coaches.Bio 
                                    FROM Users INNER JOIN Coaches ON Users.Id = Coaches.UserId";
            return base.Select().Cast<Coach>().ToList();
        }

        public override void Insert(BaseEntity entity)
        {
            Coach coach = entity as Coach;
            if (coach != null)
            {
                base.Insert(coach); 
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, coach)); 
            }
        }

        public override void Update(BaseEntity entity)
        {
            Coach coach = entity as Coach;
            if (coach != null)
            {
                base.Update(coach); 
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, coach)); 
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Coach coach = entity as Coach;
            if (coach != null)
            {
                deleted.Add(new ChangeEntity(this.CreateDeleteSQL, coach)); 
                base.Delete(coach); 
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Coach c = entity as Coach;
            cmd.CommandText = "INSERT INTO Coaches (UserId, ExperienceYears, Bio) VALUES (@UserId, @ExperienceYears, @Bio)";
            cmd.Parameters.AddWithValue("@UserId", c.Id);
            cmd.Parameters.AddWithValue("@ExperienceYears", c.ExperienceYears);
            cmd.Parameters.AddWithValue("@Bio", (object)c.Bio ?? DBNull.Value);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Coach c = entity as Coach;
            cmd.CommandText = "UPDATE Coaches SET ExperienceYears = @ExperienceYears, Bio = @Bio WHERE UserId = @UserId";
            cmd.Parameters.AddWithValue("@ExperienceYears", c.ExperienceYears);
            cmd.Parameters.AddWithValue("@Bio", (object)c.Bio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UserId", c.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Coach c = entity as Coach;
            cmd.CommandText = "DELETE FROM Coaches WHERE UserId = @UserId";
            cmd.Parameters.AddWithValue("@UserId", c.Id);
        }
        public Coach SelectById(int id)
        {
            command.CommandText = $@"SELECT Users.*, Coaches.ExperienceYears, Coaches.Bio 
                             FROM Users INNER JOIN Coaches ON Users.Id = Coaches.UserId 
                             WHERE Users.Id = {id}";
            List<Coach> list = base.Select().Cast<Coach>().ToList();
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
