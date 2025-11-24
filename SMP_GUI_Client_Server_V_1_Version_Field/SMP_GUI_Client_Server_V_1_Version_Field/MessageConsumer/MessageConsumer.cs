using SMP_Library;
using System;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;

namespace SMPClientConsumer
{
    internal class MessageConsumer
    {
        public static event EventHandler<SMPResponsePacketEventArgs> SMPResponsePacketRecieved;

        public static bool SendSmpPacket(string serverIpAddress, int port, SmpPacket smpPacket)
        {
            try
            {
                TcpClient client = new TcpClient(serverIpAddress, port);
                NetworkStream networkStream = client.GetStream();

                //Send the SMP packet
                StreamWriter writer = new StreamWriter(networkStream);
                writer.WriteLine(smpPacket);
                writer.Flush();

                //Receive SMP Response from server
                StreamReader reader = new StreamReader(networkStream);
                string responsePacket = reader.ReadToEnd();

                //Done with the server
                reader.Close();
                writer.Close();

                ProcessSmpResponsePacket(responsePacket);
                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show("Unable to connect to server:\n" + e.Message,
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private static void ProcessSmpResponsePacket(string responsePacket)
        {
            SMPResponsePacketEventArgs eventArgs = new SMPResponsePacketEventArgs(responsePacket);

            if (SMPResponsePacketRecieved != null) SMPResponsePacketRecieved(null, eventArgs);
        }
    }
}
