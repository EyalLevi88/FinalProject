using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class GroupRegistrationDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new GroupRegistration(0, null, null, DateTime.Now, "");
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            GroupRegistration reg = entity as GroupRegistration;
            reg.Id = (int)reader["Id"];
            reg.RegistrationDate = (DateTime)reader["RegistrationDate"];
            reg.Status = reader["Status"].ToString();

            int traineeId = (int)reader["TraineeId"];
            int groupId = (int)reader["GroupId"];

            reg.Trainee = new TraineeDB().SelectById(traineeId);
            reg.Group = new TrainingGroupDB().SelectById(groupId);

            return reg;
        }

        public List<GroupRegistration> SelectAll()
        {
            command.CommandText = "SELECT * FROM GroupRegistrations";
            return base.Select().Cast<GroupRegistration>().ToList();
        }

        public GroupRegistration SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM GroupRegistrations WHERE Id = {id}";
            List<GroupRegistration> list = base.Select().Cast<GroupRegistration>().ToList();
            return list.Count > 0 ? list[0] : null;
        }

        public int Insert(GroupRegistration reg)
        {
            string sqlStr = $"INSERT INTO GroupRegistrations (TraineeId, GroupId, RegistrationDate, Status) " +
                            $"VALUES ({reg.Trainee.Id}, {reg.Group.Id}, '{reg.RegistrationDate:yyyy-MM-dd HH:mm:ss}', N'{reg.Status}')";
            return base.SaveChanges(sqlStr);
        }

        public int Update(GroupRegistration reg)
        {
            string sqlStr = $"UPDATE GroupRegistrations SET Status = N'{reg.Status}' WHERE Id = {reg.Id}";
            return base.SaveChanges(sqlStr);
        }

        public int Delete(GroupRegistration reg)
        {
            string sqlStr = $"DELETE FROM GroupRegistrations WHERE Id = {reg.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
