// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGScriptAnswerPacket : IMessage<CGScriptAnswerPacket>
    {
        private static readonly MessageParser<CGScriptAnswerPacket> _parser = new MessageParser<CGScriptAnswerPacket>(() => new CGScriptAnswerPacket());
        
        public static MessageParser<CGScriptAnswerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGScriptAnswerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint answer_;
        public uint Answer
        {
            get { return answer_; }
            set { answer_ = value; }
        }

        public CGScriptAnswerPacket Clone() { return new CGScriptAnswerPacket(this); }

        public CGScriptAnswerPacket(CGScriptAnswerPacket other) : this()
        {
            answer_ = other.answer_;
        }

        public override bool Equals(object other) { return Equals(other as CGScriptAnswerPacket); }
        
        public bool Equals(CGScriptAnswerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGScriptAnswerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
