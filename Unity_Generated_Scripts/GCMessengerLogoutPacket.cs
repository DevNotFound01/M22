// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMessengerLogoutPacket : IMessage<GCMessengerLogoutPacket>
    {
        private static readonly MessageParser<GCMessengerLogoutPacket> _parser = new MessageParser<GCMessengerLogoutPacket>(() => new GCMessengerLogoutPacket());
        
        public static MessageParser<GCMessengerLogoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMessengerLogoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public GCMessengerLogoutPacket Clone() { return new GCMessengerLogoutPacket(this); }

        public GCMessengerLogoutPacket(GCMessengerLogoutPacket other) : this()
        {
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as GCMessengerLogoutPacket); }
        
        public bool Equals(GCMessengerLogoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMessengerLogoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
