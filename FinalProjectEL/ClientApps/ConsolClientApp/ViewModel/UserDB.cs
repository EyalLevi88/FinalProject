using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolClientApp.ViewModel
{
    public class UserDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new User(0, "", "", "", "", "", "", null, DateTime.Now);
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User user = entity as User;
            user.Id = (int)reader["Id"];
            user.FirstName = reader["FirstName"].ToString();
            user.LastName = reader["LastName"].ToString();
            user.Email = reader["Email"].ToString();
            user.Password = reader["Password"].ToString();
            user.PhoneNumber = reader["PhoneNumber"].ToString();
            user.City = reader["City"].ToString();
            user.BirthDate = (DateTime)reader["BirthDate"];

            int areaId = (int)reader["AreaId"];
            AreaDB areaDB = new AreaDB();
            user.Area = areaDB.SelectById(areaId);

            return user;
        }

        public List<User> SelectAll()
        {
            command.CommandText = "SELECT * FROM Users";
            return base.Select().Cast<User>().ToList();
        }

        public User Login(string email, string password)
        {
            command.CommandText = $"SELECT * FROM Users WHERE Email = '{email}' AND Password = '{password}'";
            List<User> list = base.Select().Cast<User>().ToList();
            return list.Count > 0 ? list[0] : null;
        }
    }
}
