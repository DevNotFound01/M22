// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCLoginVersionAnswerPacket : IMessage<GCLoginVersionAnswerPacket>
    {
        private static readonly MessageParser<GCLoginVersionAnswerPacket> _parser = new MessageParser<GCLoginVersionAnswerPacket>(() => new GCLoginVersionAnswerPacket());
        
        public static MessageParser<GCLoginVersionAnswerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCLoginVersionAnswerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool answer_;
        public bool Answer
        {
            get { return answer_; }
            set { answer_ = value; }
        }

        public GCLoginVersionAnswerPacket Clone() { return new GCLoginVersionAnswerPacket(this); }

        public GCLoginVersionAnswerPacket(GCLoginVersionAnswerPacket other) : this()
        {
            answer_ = other.answer_;
        }

        public override bool Equals(object other) { return Equals(other as GCLoginVersionAnswerPacket); }
        
        public bool Equals(GCLoginVersionAnswerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCLoginVersionAnswerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
