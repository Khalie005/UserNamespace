using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserNamespace;

namespace UserNamespace
{
    public partial class Form1 : Form
    {
        Administrator admin;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pass = password.Text;
            if (string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("All fields are required!");
                return;
            }

            if (password.MaxLength < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long!");
                return;
            }



            Administrator admin = new Administrator("Alice", "admin123", "12345");
            bool login = admin.verifyLogin("admin123", "12345");
            if (login)
            {
                MessageBox.Show("Login successful!");
            }
            else
            {
                MessageBox.Show("Login failed!");
            }

            admin.updatePassword("newpassword");
            admin.updateAdminName("Alice Smith");
            admin.displayInfo();
        }
        public void displayInfo()
        {
            MessageBox.Show("Administrator Name: " + admin.getAdminName());
        }

        }
    }

