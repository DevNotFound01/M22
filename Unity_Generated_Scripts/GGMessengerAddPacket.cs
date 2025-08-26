// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGMessengerAddPacket : IMessage<GGMessengerAddPacket>
    {
        private static readonly MessageParser<GGMessengerAddPacket> _parser = new MessageParser<GGMessengerAddPacket>(() => new GGMessengerAddPacket());
        
        public static MessageParser<GGMessengerAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGMessengerAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString account_;
        public Google.Protobuf.ByteString Account
        {
            get { return account_; }
            set { account_ = value; }
        }

        private Google.Protobuf.ByteString companion_;
        public Google.Protobuf.ByteString Companion
        {
            get { return companion_; }
            set { companion_ = value; }
        }

        public GGMessengerAddPacket Clone() { return new GGMessengerAddPacket(this); }

        public GGMessengerAddPacket(GGMessengerAddPacket other) : this()
        {
            account_ = other.account_;
            companion_ = other.companion_;
        }

        public override bool Equals(object other) { return Equals(other as GGMessengerAddPacket); }
        
        public bool Equals(GGMessengerAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGMessengerAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
