using ConsolClientApp.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
            user.Area = new AreaDB().SelectById(areaId);

            return user;
        }

        public List<User> SelectAll()
        {
            command.CommandText = "SELECT * FROM Users";
            command.Parameters.Clear();
            return base.Select().Cast<User>().ToList();
        }

        public User SelectByEmail(string email)
        {
            command.CommandText = "SELECT * FROM Users WHERE Email = @Email";
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@Email", email);
            return base.Select().Cast<User>().FirstOrDefault();
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            User u = entity as User;
            cmd.CommandText = @"INSERT INTO Users (FirstName, LastName, Email, Password, PhoneNumber, City, AreaId, BirthDate)
                                VALUES (@FirstName, @LastName, @Email, @Password, @PhoneNumber, @City, @AreaId, @BirthDate)";
            cmd.Parameters.AddWithValue("@FirstName", u.FirstName);
            cmd.Parameters.AddWithValue("@LastName", u.LastName);
            cmd.Parameters.AddWithValue("@Email", u.Email);
            cmd.Parameters.AddWithValue("@Password", u.Password);
            cmd.Parameters.AddWithValue("@PhoneNumber", u.PhoneNumber);
            cmd.Parameters.AddWithValue("@City", u.City);
            cmd.Parameters.AddWithValue("@AreaId", u.Area.Id);
            cmd.Parameters.AddWithValue("@BirthDate", u.BirthDate);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            User u = entity as User;
            cmd.CommandText = @"UPDATE Users 
                                SET FirstName = @FirstName, LastName = @LastName, Email = @Email, 
                                    Password = @Password, PhoneNumber = @PhoneNumber, City = @City, 
                                    AreaId = @AreaId, BirthDate = @BirthDate 
                                WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@FirstName", u.FirstName);
            cmd.Parameters.AddWithValue("@LastName", u.LastName);
            cmd.Parameters.AddWithValue("@Email", u.Email);
            cmd.Parameters.AddWithValue("@Password", u.Password);
            cmd.Parameters.AddWithValue("@PhoneNumber", u.PhoneNumber);
            cmd.Parameters.AddWithValue("@City", u.City);
            cmd.Parameters.AddWithValue("@AreaId", u.Area.Id);
            cmd.Parameters.AddWithValue("@BirthDate", u.BirthDate);
            cmd.Parameters.AddWithValue("@Id", u.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            User u = entity as User;
            cmd.CommandText = "DELETE FROM Users WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", u.Id);
        }
    }
}
