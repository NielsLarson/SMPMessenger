using SMP_Library;
using CryptographyUtilities;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace SMPServer
{
    internal class MessageServer
    {
        public static event EventHandler<PacketEventArgs> PacketRecieved;
        public const string PublicKeyFile = "public.key";
        public const string PrivateKeyFile = "private.key";

        public static void Start(object o)
        {
            if (!File.Exists(PublicKeyFile) || !File.Exists(PrivateKeyFile))
            {
                Encryption.GeneratePublicPrivateKeyPair(PublicKeyFile, PrivateKeyFile);
            }

            FormSmpServer form = o as FormSmpServer;

            if (form != null)
            {
                IPAddress iPAddress = IPAddress.Parse(form.IpAddress);
                int port = form.Port;

                TcpListener server = new TcpListener(iPAddress, port);

                server.Start();

                while (true)
                {
                    TcpClient connection = server.AcceptTcpClient();

                    ProcessConnection(connection);
                }
            }
        }

        public static void ProcessConnection(TcpClient connection)
        {
            NetworkStream networkStream = connection.GetStream();

            StreamReader networkStreamReader = new StreamReader(networkStream);

            string version = networkStreamReader.ReadLine();

            if (version == Enumerations.SmpVersion.Version_2_0.ToString())
            {
                string messageType = networkStreamReader.ReadLine();

                if (messageType == Enumerations.SmpMessageType.PutMessage.ToString())
                {
                    string userId = networkStreamReader.ReadLine();
                    string password = networkStreamReader.ReadLine();
                    string priority = networkStreamReader.ReadLine();
                    string dateTime = networkStreamReader.ReadLine();
                    string message = networkStreamReader.ReadLine();

                    SmpPacket smpPacket = new SmpPacket(version, messageType, userId, password, priority, dateTime, message);

                    ProcessSmpPutPacket(smpPacket);

                    string responsePacket = "Received Packet: " + DateTime.Now + Environment.NewLine;

                    SendSmpResponsePacket(responsePacket, networkStream);

                    networkStreamReader.Close();

                    PacketEventArgs eventArgs = new PacketEventArgs(smpPacket);

                    if (PacketRecieved != null) PacketRecieved(null, eventArgs);
                }
                else if (messageType == Enumerations.SmpMessageType.GetMessage.ToString())
                {
                    string userId = networkStreamReader.ReadLine();
                    string password = networkStreamReader.ReadLine();
                    string priority = networkStreamReader.ReadLine();

                    SmpPacket smpPacket = ProcessSmpGetPacket(userId, password, priority);

                    string responsePacket;

                    if (smpPacket == null)
                    {
                        responsePacket = "Message Information: " + Environment.NewLine + "No messages found for this user and priority.";
                    }
                    else
                    {
                        string record = smpPacket.DateTime + Environment.NewLine;
                        record += smpPacket.Message + Environment.NewLine;

                        responsePacket = "Message Information: " + Environment.NewLine + record;

                        PacketEventArgs eventArgs = new PacketEventArgs(smpPacket);
                        if (PacketRecieved != null) PacketRecieved(null, eventArgs);
                    }

                    SendSmpResponsePacket(responsePacket, networkStream);

                    networkStreamReader.Close();
                }
            }
            else
            {
                string responsePacket = "Unsupported Version: " + version + Environment.NewLine;

                SendSmpResponsePacket(responsePacket, networkStream);

                networkStreamReader.Close();
            }
        }

        private static void ProcessSmpPutPacket(SmpPacket smpPacket)
        {
            try
            {
                if (smpPacket != null)
                {
                    string encryptedMessage = Encryption.EncryptMessage(smpPacket.Message, PublicKeyFile);

                    string record = smpPacket.Version + Environment.NewLine;
                    record += smpPacket.UserId + Environment.NewLine;
                    record += smpPacket.Password + Environment.NewLine;
                    record += smpPacket.Priority + Environment.NewLine;
                    record += smpPacket.DateTime + Environment.NewLine;
                    record += encryptedMessage + Environment.NewLine;

                    StreamWriter writer = new StreamWriter("Messages.txt", true);

                    writer.WriteLine(record);
                    writer.Flush();

                    writer.Close();
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogExeption(ex);
            }
        }

        private static SmpPacket ProcessSmpGetPacket(string userId, string password, string priority)
        {
            SmpPacket smpPacket = null;

            try
            {
                StreamReader reader = new StreamReader("Messages.txt");
                StreamWriter writer = new StreamWriter("Messages.tmp", false);

                bool consumed = false;

                while (true)
                {
                    string smpVersion = reader.ReadLine();
                    if (smpVersion == null) break;
                    string smpUserId = reader.ReadLine();
                    string smpPassword = reader.ReadLine();
                    string smpPriority = reader.ReadLine();
                    string dateTime = reader.ReadLine();
                    string encryptedMessage = reader.ReadLine();
                    string blank = reader.ReadLine();

                    if (!consumed && smpPriority == priority && smpUserId == userId && smpPassword == password)
                    {
                        string plainMessage = Encryption.DecryptMessage(encryptedMessage, PrivateKeyFile);

                        smpPacket = new SmpPacket(smpVersion, Enumerations.SmpMessageType.GetMessage.ToString(),
                        smpUserId, smpPassword, smpPriority, dateTime, plainMessage);
                        consumed = true;
                    }
                    else
                    {
                        writer.WriteLine(smpVersion);
                        writer.WriteLine(smpUserId);
                        writer.WriteLine(smpPassword);
                        writer.WriteLine(smpPriority);
                        writer.WriteLine(dateTime);
                        writer.WriteLine(encryptedMessage);
                        writer.WriteLine(blank);
                    }
                }
                reader.Close();
                writer.Close();

                File.Delete("Messages.txt");
                File.Move("Messages.tmp", "Messages.txt");

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogExeption(ex);
            }

            return smpPacket;
        }
        private static void SendSmpResponsePacket(String responsePacket, NetworkStream dataStream)
        {
            StreamWriter writer = new StreamWriter(dataStream);

            writer.WriteLine(responsePacket);

            writer.Close();
        }
    }
}
