// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMessengerBlockLogoutPacket : IMessage<GCMessengerBlockLogoutPacket>
    {
        private static readonly MessageParser<GCMessengerBlockLogoutPacket> _parser = new MessageParser<GCMessengerBlockLogoutPacket>(() => new GCMessengerBlockLogoutPacket());
        
        public static MessageParser<GCMessengerBlockLogoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMessengerBlockLogoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public GCMessengerBlockLogoutPacket Clone() { return new GCMessengerBlockLogoutPacket(this); }

        public GCMessengerBlockLogoutPacket(GCMessengerBlockLogoutPacket other) : this()
        {
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as GCMessengerBlockLogoutPacket); }
        
        public bool Equals(GCMessengerBlockLogoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMessengerBlockLogoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
