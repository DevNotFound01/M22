// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGQuestConfirmPacket : IMessage<CGQuestConfirmPacket>
    {
        private static readonly MessageParser<CGQuestConfirmPacket> _parser = new MessageParser<CGQuestConfirmPacket>(() => new CGQuestConfirmPacket());
        
        public static MessageParser<CGQuestConfirmPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGQuestConfirmPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint answer_;
        public uint Answer
        {
            get { return answer_; }
            set { answer_ = value; }
        }

        private uint request_pid_;
        public uint RequestPid
        {
            get { return request_pid_; }
            set { request_pid_ = value; }
        }

        public CGQuestConfirmPacket Clone() { return new CGQuestConfirmPacket(this); }

        public CGQuestConfirmPacket(CGQuestConfirmPacket other) : this()
        {
            answer_ = other.answer_;
            request_pid_ = other.request_pid_;
        }

        public override bool Equals(object other) { return Equals(other as CGQuestConfirmPacket); }
        
        public bool Equals(CGQuestConfirmPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGQuestConfirmPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
