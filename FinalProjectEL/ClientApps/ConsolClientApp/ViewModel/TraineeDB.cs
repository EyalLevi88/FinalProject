using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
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
            base.CreateModel(trainee); // ממלא את כל שדות ה-User

            int levelId = (int)reader["LevelId"];
            int targetId = (int)reader["TargetId"];

            FitnessLevelDB levelDB = new FitnessLevelDB();
            TargetUnitDB targetDB = new TargetUnitDB();

            trainee.Level = levelDB.SelectById(levelId);
            trainee.Target = targetDB.SelectById(targetId);
            trainee.HasExperience = (bool)reader["HasExperience"];

            return trainee;
        }

        public new List<Trainee> SelectAll()
        {
            command.CommandText = @"SELECT Users.*, Trainees.LevelId, Trainees.TargetId, Trainees.HasExperience 
                                    FROM Users INNER JOIN Trainees ON Users.Id = Trainees.UserId";
            return base.Select().Cast<Trainee>().ToList();
        }
        public Trainee SelectById(int id)
        {
            command.CommandText = $@"SELECT Users.*, Trainees.LevelId, Trainees.TargetId, Trainees.HasExperience 
                             FROM Users INNER JOIN Trainees ON Users.Id = Trainees.UserId 
                             WHERE Users.Id = {id}";
            List<Trainee> list = base.Select().Cast<Trainee>().ToList();
            return list.Count > 0 ? list[0] : null;
        }
    }
}
