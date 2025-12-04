using System;

namespace SMP_Library
{
    public class SMPResponsePacketEventArgs : EventArgs
    {
        public SmpPacket SmpPacket;
        public string ResponseMessage;

        public SMPResponsePacketEventArgs(SmpPacket smpPacket)
        {
            SmpPacket = smpPacket;
            ResponseMessage = smpPacket != null ? smpPacket.ToString() : null;
        }

        public SMPResponsePacketEventArgs(string responseMessage)
        {
            ResponseMessage = responseMessage;
            SmpPacket = null;
        }
    }
}
