// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGXTRAPAckPacket : IMessage<CGXTRAPAckPacket>
    {
        private static readonly MessageParser<CGXTRAPAckPacket> _parser = new MessageParser<CGXTRAPAckPacket>(() => new CGXTRAPAckPacket());
        
        public static MessageParser<CGXTRAPAckPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGXTRAPAckPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString packet_data_;
        public Google.Protobuf.ByteString PacketData
        {
            get { return packet_data_; }
            set { packet_data_ = value; }
        }

        public CGXTRAPAckPacket Clone() { return new CGXTRAPAckPacket(this); }

        public CGXTRAPAckPacket(CGXTRAPAckPacket other) : this()
        {
            packet_data_ = other.packet_data_;
        }

        public override bool Equals(object other) { return Equals(other as CGXTRAPAckPacket); }
        
        public bool Equals(CGXTRAPAckPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGXTRAPAckPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
