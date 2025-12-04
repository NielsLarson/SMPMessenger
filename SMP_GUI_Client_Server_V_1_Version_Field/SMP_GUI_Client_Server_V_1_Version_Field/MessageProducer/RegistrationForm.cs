using SMP_Library;
using CryptographyUtilities;
using System;
using System.IO;
using System.Windows.Forms;

namespace SMPClientProducer
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm(string ipAddress, int port)
        {
            InitializeComponent();
            textBoxServerIPAddress.Text = ipAddress;
            textBoxPortNumber.Text = port.ToString();
        }

        private string serverResponse = "";

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = textBoxUserId.Text.Trim();
                string password = textBoxPassword.Text;

                // Validating user inputs
                if (string.IsNullOrEmpty(userId))
                {
                    MessageBox.Show("User ID cannot be empty.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Password cannot be empty.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get path for server's public key file
                string publicKeyFile = "public.key";
                
                // Request the public key from server
                if (!File.Exists(publicKeyFile))
                {
                    MessageBox.Show("Server public key not found. Please ensure the server is running and the public key file is available.", 
                        "Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Encrypt the user password with the server public key
                string encryptedPassword = Encryption.EncryptMessage(password, publicKeyFile);

                // Build SMP packet with registration details
                SmpPacket smpPacket = new SmpPacket(
                    Enumerations.SmpVersion.Version_3_0.ToString(),
                    Enumerations.SmpMessageType.Register.ToString(),
                    userId,
                    encryptedPassword,
                    "0",
                    DateTime.Now.ToString(),
                    "Registration Request");

                MessageProducer.SMPResponsePacketRecieved += OnResponseReceived;

                // Send packet
                string serverIp = textBoxServerIPAddress.Text;
                int serverPort = int.Parse(textBoxPortNumber.Text);
                
                bool success = MessageProducer.SendSmpPacket(serverIp, serverPort, smpPacket);

                MessageProducer.SMPResponsePacketRecieved -= OnResponseReceived;

                if (success)
                {
                    MessageBox.Show(serverResponse, "Registration Status", 
                        MessageBoxButtons.OK, 
                        serverResponse.Contains("Successful") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                    
                    if (serverResponse.Contains("Successful"))
                    {
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message, "Registration Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExceptionLogger.LogExeption(ex);
            }
        }

        private void OnResponseReceived(object sender, SMPResponsePacketEventArgs e)
        {
            serverResponse = e.ResponseMessage;
        }
    }
}
