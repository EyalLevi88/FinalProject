using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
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

        public Coach SelectById(int id)
        {
            command.CommandText = $@"SELECT Users.*, Coaches.ExperienceYears, Coaches.Bio 
                                     FROM Users INNER JOIN Coaches ON Users.Id = Coaches.UserId 
                                     WHERE Users.Id = {id}";
            List<Coach> list = base.Select().Cast<Coach>().ToList();
            return list.Count > 0 ? list[0] : null;
        }

        public int Insert(Coach coach)
        {
            string sqlStr = $"INSERT INTO Coaches (UserId, ExperienceYears, Bio) VALUES ({coach.Id}, {coach.ExperienceYears}, N'{coach.Bio}')";
            return base.SaveChanges(sqlStr);
        }

        public int Update(Coach coach)
        {
            string sqlStr = $"UPDATE Coaches SET ExperienceYears = {coach.ExperienceYears}, Bio = N'{coach.Bio}' WHERE UserId = {coach.Id}";
            return base.SaveChanges(sqlStr);
        }

        public int Delete(Coach coach)
        {
            string sqlStr = $"DELETE FROM Coaches WHERE UserId = {coach.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
