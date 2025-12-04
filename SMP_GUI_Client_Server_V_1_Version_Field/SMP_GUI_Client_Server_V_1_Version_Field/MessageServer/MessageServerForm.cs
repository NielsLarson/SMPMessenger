using SMP_Library;
using CryptographyUtilities;
using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace SMPServer
{
    public partial class FormSmpServer : Form
    {
        public string IpAddress;
        public int Port;

        public FormSmpServer()
        {
            InitializeComponent();
        }

        private void buttonStartServer_Click(object sender, EventArgs e)
        {
            try
            {
                IpAddress = textBoxServerIPAddress.Text;
                Port = int.Parse(textBoxPortNumber.Text);

                MessageServer.PacketRecieved += SMPServer_PacketRecieved;

                ThreadPool.QueueUserWorkItem(MessageServer.Start, this);

                MessageBox.Show("Server started...", "Server Status", MessageBoxButtons.OK, MessageBoxIcon.Information);

                buttonStartServer.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogExeption(ex);
            }
        }

        private void SMPServer_PacketRecieved(object sender, PacketEventArgs eventArgs)
        {
            try
            {
                Invoke(new EventHandler<PacketEventArgs>(SMPPacketReceived), sender, eventArgs);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogExeption(ex);
            }
        }

        private void SMPPacketReceived(object sender, PacketEventArgs eventArgs)
        {
            try
            {
                if (eventArgs != null)
                {
                    string messageType = eventArgs.SmpPacket.MessageType.ToString();
                    string messagePriority = eventArgs.SmpPacket.Priority;
                    string userId = eventArgs.SmpPacket.UserId;
                    string password = eventArgs.SmpPacket.Password;

                    textBoxMessageType.Text = messageType;
                    textBoxMessagePriority.Text = messagePriority;
                    textBoxUserId.Text = userId;
                    textBoxPassword.Text = password;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogExeption(ex);
            }
        }

        private void buttonShowMessages_Click(object sender, EventArgs e)
        {
            textBoxMessages.Clear();

            try
            {
                bool filterByPriority = false;
                string requestedPriority = "";

                if (radioButtonPriorityLow.Checked)
                {
                    filterByPriority = true;
                    requestedPriority = "1";
                }
                else if (radioButtonPriorityMedium.Checked)
                {
                    filterByPriority = true;
                    requestedPriority = "2";
                }
                else if (radioButtonPriorityHigh.Checked)
                {
                    filterByPriority = true;
                    requestedPriority = "3";
                }

                StreamReader reader = new StreamReader("Messages.txt");

                string version = reader.ReadLine();

                while (version != null)
                {
                    string userId = reader.ReadLine();
                    string password = reader.ReadLine();
                    string priority = reader.ReadLine();
                    string dateTime = reader.ReadLine();
                    string encryptedMessage = reader.ReadLine();
                    string emptyLine = reader.ReadLine();

                    string plainMessage = Encryption.DecryptMessage(encryptedMessage, MessageServer.PrivateKeyFile);

                    bool include = true;
                    if (filterByPriority)
                    {
                        include = (priority == requestedPriority);
                    }

                    if (include)
                    {
                        string record = "Version: " + version + Environment.NewLine;
                        record += "User ID: " + userId + Environment.NewLine;
                        record += "Password: " + password + Environment.NewLine;
                        record += "Priority: " + priority + Environment.NewLine;
                        record += "Date/Time: " + dateTime + Environment.NewLine;
                        record += "Message: " + plainMessage + Environment.NewLine;

                        textBoxMessages.AppendText(record + Environment.NewLine);
                    }
                    version = reader.ReadLine();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogExeption(ex);
            }
        }

        private void buttonManageUsers_Click(object sender, EventArgs e)
        {
            try
            {
                UserManagementForm userForm = new UserManagementForm();
                userForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening user management form: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExceptionLogger.LogExeption(ex);
            }
        }
    }
}