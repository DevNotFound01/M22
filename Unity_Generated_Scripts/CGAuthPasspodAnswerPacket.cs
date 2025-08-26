// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuthPasspodAnswerPacket : IMessage<CGAuthPasspodAnswerPacket>
    {
        private static readonly MessageParser<CGAuthPasspodAnswerPacket> _parser = new MessageParser<CGAuthPasspodAnswerPacket>(() => new CGAuthPasspodAnswerPacket());
        
        public static MessageParser<CGAuthPasspodAnswerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuthPasspodAnswerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString answer_;
        public Google.Protobuf.ByteString Answer
        {
            get { return answer_; }
            set { answer_ = value; }
        }

        public CGAuthPasspodAnswerPacket Clone() { return new CGAuthPasspodAnswerPacket(this); }

        public CGAuthPasspodAnswerPacket(CGAuthPasspodAnswerPacket other) : this()
        {
            answer_ = other.answer_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuthPasspodAnswerPacket); }
        
        public bool Equals(CGAuthPasspodAnswerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuthPasspodAnswerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
