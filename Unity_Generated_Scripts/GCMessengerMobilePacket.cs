// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMessengerMobilePacket : IMessage<GCMessengerMobilePacket>
    {
        private static readonly MessageParser<GCMessengerMobilePacket> _parser = new MessageParser<GCMessengerMobilePacket>(() => new GCMessengerMobilePacket());
        
        public static MessageParser<GCMessengerMobilePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMessengerMobilePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint state_;
        public uint State
        {
            get { return state_; }
            set { state_ = value; }
        }

        public GCMessengerMobilePacket Clone() { return new GCMessengerMobilePacket(this); }

        public GCMessengerMobilePacket(GCMessengerMobilePacket other) : this()
        {
            name_ = other.name_;
            state_ = other.state_;
        }

        public override bool Equals(object other) { return Equals(other as GCMessengerMobilePacket); }
        
        public bool Equals(GCMessengerMobilePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMessengerMobilePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
