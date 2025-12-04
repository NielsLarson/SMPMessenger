using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace SMP_Library
{
    public class Encryption
    {
        public static string EncryptMessage(string message, string publicKeyFile)
        {

            byte[] messageBytes = Encoding.Unicode.GetBytes(message);

            RSAParameters rsaParams = GetRsaParameters(publicKeyFile);

            RSACryptoServiceProvider cryptoService = new RSACryptoServiceProvider();
            cryptoService.ImportParameters(rsaParams);

            byte[] encryptedMessageBytes = cryptoService.Encrypt(messageBytes, false);

            string encryptedMessage = Convert.ToBase64String(encryptedMessageBytes);

            return encryptedMessage;
        }
        public static string DecryptMessage(string encryptedMessage, string privateKeyFile)
        {
            byte[] encryptedMessageBytes = Convert.FromBase64String(encryptedMessage);

            RSAParameters rsaParams = GetRsaParameters(privateKeyFile);

            RSACryptoServiceProvider cryptoService = new RSACryptoServiceProvider();
            cryptoService.ImportParameters(rsaParams);

            byte[] decryptedMessageBytes = cryptoService.Decrypt(encryptedMessageBytes, false);

            string decryptedMessage = Encoding.Unicode.GetString(decryptedMessageBytes);

            return decryptedMessage;
        }
        public static string EncryptMessageToFile(string message, string publicKeyFile, string encryptedMessageFile)
        {
            string encryptedMessage = EncryptMessage(message, publicKeyFile);

            File.WriteAllText(encryptedMessageFile, encryptedMessage);

            return encryptedMessage;
        }
        public static string DecryptMessageFromFile(string encryptedMessageFile, string privateKeyFile)
        {
            string encryptedMessage = File.ReadAllText(encryptedMessageFile);
 
            string decryptedMessage = DecryptMessage(encryptedMessage, privateKeyFile);

            return decryptedMessage;
        }
        private static RSAParameters GetRsaParameters(string keyFile)
        {
            string keyString = File.ReadAllText(keyFile);

            StringReader stringReader = new StringReader(keyString);
            XmlSerializer serializer = new XmlSerializer(typeof(RSAParameters));
            RSAParameters key = (RSAParameters)serializer.Deserialize(stringReader);

            return key;
        }

        public static void GeneratePublicPrivateKeyPair(string publicKeyFile, string privateKeyFile)
        {
            RSACryptoServiceProvider cryptoService = new RSACryptoServiceProvider(2048);

            RSAParameters publicKey = cryptoService.ExportParameters(false);

            StringWriter stringWriter = new StringWriter();
            XmlSerializer serializer = new XmlSerializer(typeof(RSAParameters));
            serializer.Serialize(stringWriter, publicKey);
            string publicKeyString = stringWriter.ToString();

            File.WriteAllText(publicKeyFile, publicKeyString);

            RSAParameters privateKey = cryptoService.ExportParameters(true);

            stringWriter = new StringWriter();
            serializer = new XmlSerializer(typeof(RSAParameters));
            serializer.Serialize(stringWriter, privateKey);
            string privateKeyString = stringWriter.ToString();

            File.WriteAllText(privateKeyFile, privateKeyString);
        }
    }
}
