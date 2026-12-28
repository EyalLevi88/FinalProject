using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class NotificationDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Notification(0, null, null, "", "", DateTime.Now, false);
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Notification notification = entity as Notification;
            notification.Id = (int)reader["Id"];
            notification.Title = reader["Title"].ToString();
            notification.Message = reader["Message"].ToString();
            notification.CreatedAt = (DateTime)reader["CreatedAt"];
            notification.IsRead = (bool)reader["IsRead"];

            notification.Trainee = new TraineeDB().SelectById((int)reader["TraineeId"]);
            notification.Group = new TrainingGroupDB().SelectById((int)reader["GroupId"]);

            return notification;
        }

        public List<Notification> SelectAll()
        {
            command.CommandText = "SELECT * FROM Notifications";
            return base.Select().Cast<Notification>().ToList();
        }

        public List<Notification> SelectByTraineeId(int traineeId)
        {
            command.CommandText = "SELECT * FROM Notifications WHERE TraineeId = @TraineeId ORDER BY CreatedAt DESC";
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@TraineeId", traineeId);
            return base.Select().Cast<Notification>().ToList();
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Notification n = entity as Notification;
            cmd.CommandText = @"INSERT INTO Notifications (TraineeId, GroupId, Title, Message, CreatedAt, IsRead) 
                                VALUES (@TraineeId, @GroupId, @Title, @Message, @CreatedAt, @IsRead)";
            cmd.Parameters.AddWithValue("@TraineeId", n.Trainee.Id);
            cmd.Parameters.AddWithValue("@GroupId", n.Group.Id);
            cmd.Parameters.AddWithValue("@Title", n.Title);
            cmd.Parameters.AddWithValue("@Message", n.Message);
            cmd.Parameters.AddWithValue("@CreatedAt", n.CreatedAt);
            cmd.Parameters.AddWithValue("@IsRead", n.IsRead);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Notification n = entity as Notification;
            cmd.CommandText = "UPDATE Notifications SET Title = @Title, Message = @Message, IsRead = @IsRead WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Title", n.Title);
            cmd.Parameters.AddWithValue("@Message", n.Message);
            cmd.Parameters.AddWithValue("@IsRead", n.IsRead);
            cmd.Parameters.AddWithValue("@Id", n.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Notification n = entity as Notification;
            cmd.CommandText = "DELETE FROM Notifications WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", n.Id);
        }
    }
}
