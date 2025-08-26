// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGMessengerBlockAddPacket : IMessage<GGMessengerBlockAddPacket>
    {
        private static readonly MessageParser<GGMessengerBlockAddPacket> _parser = new MessageParser<GGMessengerBlockAddPacket>(() => new GGMessengerBlockAddPacket());
        
        public static MessageParser<GGMessengerBlockAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGMessengerBlockAddPacket() { OnConstruction(); }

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

        public GGMessengerBlockAddPacket Clone() { return new GGMessengerBlockAddPacket(this); }

        public GGMessengerBlockAddPacket(GGMessengerBlockAddPacket other) : this()
        {
            account_ = other.account_;
            companion_ = other.companion_;
        }

        public override bool Equals(object other) { return Equals(other as GGMessengerBlockAddPacket); }
        
        public bool Equals(GGMessengerBlockAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGMessengerBlockAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
