// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCQuestConfirmPacket : IMessage<GCQuestConfirmPacket>
    {
        private static readonly MessageParser<GCQuestConfirmPacket> _parser = new MessageParser<GCQuestConfirmPacket>(() => new GCQuestConfirmPacket());
        
        public static MessageParser<GCQuestConfirmPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCQuestConfirmPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        private int timeout_;
        public int Timeout
        {
            get { return timeout_; }
            set { timeout_ = value; }
        }

        private uint request_pid_;
        public uint RequestPid
        {
            get { return request_pid_; }
            set { request_pid_ = value; }
        }

        public GCQuestConfirmPacket Clone() { return new GCQuestConfirmPacket(this); }

        public GCQuestConfirmPacket(GCQuestConfirmPacket other) : this()
        {
            message_ = other.message_;
            timeout_ = other.timeout_;
            request_pid_ = other.request_pid_;
        }

        public override bool Equals(object other) { return Equals(other as GCQuestConfirmPacket); }
        
        public bool Equals(GCQuestConfirmPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCQuestConfirmPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
