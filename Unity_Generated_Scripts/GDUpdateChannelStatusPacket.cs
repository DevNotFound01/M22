// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDUpdateChannelStatusPacket : IMessage<GDUpdateChannelStatusPacket>
    {
        private static readonly MessageParser<GDUpdateChannelStatusPacket> _parser = new MessageParser<GDUpdateChannelStatusPacket>(() => new GDUpdateChannelStatusPacket());
        
        public static MessageParser<GDUpdateChannelStatusPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDUpdateChannelStatusPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint port_;
        public uint Port
        {
            get { return port_; }
            set { port_ = value; }
        }

        private uint status_;
        public uint Status
        {
            get { return status_; }
            set { status_ = value; }
        }

        public GDUpdateChannelStatusPacket Clone() { return new GDUpdateChannelStatusPacket(this); }

        public GDUpdateChannelStatusPacket(GDUpdateChannelStatusPacket other) : this()
        {
            port_ = other.port_;
            status_ = other.status_;
        }

        public override bool Equals(object other) { return Equals(other as GDUpdateChannelStatusPacket); }
        
        public bool Equals(GDUpdateChannelStatusPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDUpdateChannelStatusPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
