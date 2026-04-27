using System;
using APPLICATION.HELPER;
using APPLICATION.MODELS;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace APPLICATION.SERVICES
{
    internal class LoginRegiter
    {
        public USER Login(string username, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT * FROM users 
                                 WHERE username=@username 
                                 AND password_hash=@password";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password",(password));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new USER
                    {
                        UserId = reader.GetInt32("user_id"),
                        Username = reader.GetString("username"),
                        Role = reader.GetString("role"),
                        FirstName = reader.GetString("first_name"),
                        LastName = reader.GetString("last_name"),
                        IsActive  = reader.GetBoolean("is_active"),
                        IsApproved = reader.GetBoolean("is_approved")

                    };
                }

                return null;
            }
        }

        public bool Register(USER user)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO users
                (role,username,email,password_hash,first_name,last_name,is_approved)
                VALUES
                (@role,@username,@email,@password,@first,@last,0)";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@role", user.Role);
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@password",(user.PasswordHash));
                        cmd.Parameters.AddWithValue("@first", user.FirstName);
                        cmd.Parameters.AddWithValue("@last", user.LastName);

                        bool success = cmd.ExecuteNonQuery() > 0;

                      /*  if (success)
                        {
                            var logSvc = new EventLogService();
                            logSvc.AddLog(
                                null,
                                user.Role == "INSTRUCTOR" ? "REGISTER_INSTRUCTOR" : "REGISTER_STUDENT",
                                "USER",
                                user.Username,
                                "{\"email\":\"" + user.Email + "\"}"
                            );
                        }*/

                        return success;
                    }
                }
            }
            catch
            {
                return false;
            }
        }





    }
}
