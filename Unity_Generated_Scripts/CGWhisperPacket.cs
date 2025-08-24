// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGWhisperPacket : IMessage<CGWhisperPacket>
    {
        private static readonly MessageParser<CGWhisperPacket> _parser = new MessageParser<CGWhisperPacket>(() => new CGWhisperPacket());
        
        public static MessageParser<CGWhisperPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGWhisperPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_to_;
        public Google.Protobuf.ByteString NameTo
        {
            get { return name_to_; }
            set { name_to_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        private bool send_offline_;
        public bool SendOffline
        {
            get { return send_offline_; }
            set { send_offline_ = value; }
        }

        public CGWhisperPacket Clone() { return new CGWhisperPacket(this); }

        public CGWhisperPacket(CGWhisperPacket other) : this()
        {
            name_to_ = other.name_to_;
            message_ = other.message_;
            send_offline_ = other.send_offline_;
        }

        public override bool Equals(object other) { return Equals(other as CGWhisperPacket); }
        
        public bool Equals(CGWhisperPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGWhisperPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
