using SMP_Library;
using CryptographyUtilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace SMPServer
{
    public partial class UserManagementForm : Form
    {
        private const string UserCredentialsFile = "UserCredentials.txt";

        public UserManagementForm()
        {
            InitializeComponent();
        }

        private void buttonShowRegistrations_Click(object sender, EventArgs e)
        {
            if (radioButtonUserIdsOnly.Checked)
            {
                ShowUserIdsOnly();
            }
            else
            {
                ShowUserIdsAndPasswords();
            }
        }

        private void ShowUserIdsOnly()
        {
            try
            {
                textBoxUserList.Clear();

                if (!File.Exists(UserCredentialsFile))
                {
                    MessageBox.Show("No users registered yet.", "User Management", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                List<string> userIds = new List<string>();

                using (StreamReader reader = new StreamReader(UserCredentialsFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 2)
                        {
                            userIds.Add(parts[0]); // Add userId
                        }
                    }
                }

                if (userIds.Count == 0)
                {
                    textBoxUserList.AppendText("No users found." + Environment.NewLine);
                }
                else
                {
                    textBoxUserList.AppendText("Registered Users:" + Environment.NewLine);
                    textBoxUserList.AppendText(new string('-', 50) + Environment.NewLine);
                    
                    foreach (string userId in userIds)
                    {
                        textBoxUserList.AppendText("User ID: " + userId + Environment.NewLine);
                    }

                    textBoxUserList.AppendText(Environment.NewLine + "Total Users: " + userIds.Count);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error viewing users: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExceptionLogger.LogExeption(ex);
            }
        }

        private void ShowUserIdsAndPasswords()
        {
            try
            {
                textBoxUserList.Clear();

                if (!File.Exists(UserCredentialsFile))
                {
                    MessageBox.Show("No users registered yet.", "User Management", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!File.Exists(MessageServer.PrivateKeyFile))
                {
                    MessageBox.Show("Server private key not found. Cannot decrypt passwords.", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                List<Tuple<string, string>> users = new List<Tuple<string, string>>();

                using (StreamReader reader = new StreamReader(UserCredentialsFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 2)
                        {
                            string userId = parts[0];
                            string encryptedPassword = parts[1];

                            // Decrypt the password
                            string decryptedPassword = Encryption.DecryptMessage(encryptedPassword, 
                                MessageServer.PrivateKeyFile);

                            users.Add(new Tuple<string, string>(userId, decryptedPassword));
                        }
                    }
                }

                if (users.Count == 0)
                {
                    textBoxUserList.AppendText("No users found." + Environment.NewLine);
                }
                else
                {
                    textBoxUserList.AppendText("Registered Users with Passwords:" + Environment.NewLine);
                    textBoxUserList.AppendText(new string('-', 50) + Environment.NewLine);
                    
                    foreach (var user in users)
                    {
                        textBoxUserList.AppendText("User ID: " + user.Item1 + Environment.NewLine);
                        textBoxUserList.AppendText("Password: " + user.Item2 + Environment.NewLine);
                        textBoxUserList.AppendText(Environment.NewLine);
                    }

                    textBoxUserList.AppendText("Total Users: " + users.Count);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error viewing users with passwords: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExceptionLogger.LogExeption(ex);
            }
        }
    }
}
