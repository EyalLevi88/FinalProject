using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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

            reg.Trainee = new TraineeDB().SelectById((int)reader["TraineeId"]);
            reg.Group = new TrainingGroupDB().SelectById((int)reader["GroupId"]);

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
            GroupRegistration reg = entity as GroupRegistration;
            cmd.CommandText = @"INSERT INTO GroupRegistrations (TraineeId, GroupId, RegistrationDate, Status) 
                                VALUES (@TraineeId, @GroupId, @RegistrationDate, @Status)";
            cmd.Parameters.AddWithValue("@TraineeId", reg.Trainee.Id);
            cmd.Parameters.AddWithValue("@GroupId", reg.Group.Id);
            cmd.Parameters.AddWithValue("@RegistrationDate", reg.RegistrationDate);
            cmd.Parameters.AddWithValue("@Status", reg.Status);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            GroupRegistration reg = entity as GroupRegistration;
            cmd.CommandText = "UPDATE GroupRegistrations SET Status = @Status WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Status", reg.Status);
            cmd.Parameters.AddWithValue("@Id", reg.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            GroupRegistration reg = entity as GroupRegistration;
            cmd.CommandText = "DELETE FROM GroupRegistrations WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", reg.Id);
        }
    }
}
