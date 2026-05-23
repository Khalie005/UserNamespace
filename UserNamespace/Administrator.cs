using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserNamespace
{
    internal class Administrator : User
    {
        private string admin_name;

        public Administrator(string name, string id, string pass) 
            : base(id, pass) 
        {
            admin_name = name;
        }

        public override void updatePassword(string newPassword)
        {
           user_password = newPassword;
            Console.WriteLine("Administrator " + admin_name + " has updated the password.");
        }

        public void updateAdminName(string newName)
        {
            admin_name = newName;
            Console.WriteLine("Administrator name updated to: " + admin_name);
        }
        public void displayInfo()
        {
            Console.WriteLine("Administrator Name: " + admin_name);
        }

        public string getAdminName()
        {
            return admin_name;
        }

    }
}
