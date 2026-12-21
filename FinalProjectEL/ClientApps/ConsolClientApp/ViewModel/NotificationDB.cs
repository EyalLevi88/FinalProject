using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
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

            int traineeId = (int)reader["TraineeId"];
            int groupId = (int)reader["GroupId"];

            notification.Trainee = new TraineeDB().SelectById(traineeId);
            notification.Group = new TrainingGroupDB().SelectById(groupId);

            return notification;
        }

        public List<Notification> SelectAll()
        {
            command.CommandText = "SELECT * FROM Notifications";
            return base.Select().Cast<Notification>().ToList();
        }

        public List<Notification> SelectByTraineeId(int traineeId)
        {
            command.CommandText = $"SELECT * FROM Notifications WHERE TraineeId = {traineeId} ORDER BY CreatedAt DESC";
            return base.Select().Cast<Notification>().ToList();
        }

        public int Insert(Notification notification)
        {
            int isReadBit = notification.IsRead ? 1 : 0;
            string sqlStr = $"INSERT INTO Notifications (TraineeId, GroupId, Title, Message, CreatedAt, IsRead) " +
                            $"VALUES ({notification.Trainee.Id}, {notification.Group.Id}, N'{notification.Title}', N'{notification.Message}', '{notification.CreatedAt:yyyy-MM-dd HH:mm:ss}', {isReadBit})";
            return base.SaveChanges(sqlStr);
        }

        public int Update(Notification notification)
        {
            int isReadBit = notification.IsRead ? 1 : 0;
            string sqlStr = $"UPDATE Notifications SET Title = N'{notification.Title}', Message = N'{notification.Message}', IsRead = {isReadBit} WHERE Id = {notification.Id}";
            return base.SaveChanges(sqlStr);
        }

        public int Delete(Notification notification)
        {
            string sqlStr = $"DELETE FROM Notifications WHERE Id = {notification.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
