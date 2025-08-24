// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGEventRequestAnswerPacket : IMessage<CGEventRequestAnswerPacket>
    {
        private static readonly MessageParser<CGEventRequestAnswerPacket> _parser = new MessageParser<CGEventRequestAnswerPacket>(() => new CGEventRequestAnswerPacket());
        
        public static MessageParser<CGEventRequestAnswerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGEventRequestAnswerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint event_index_;
        public uint EventIndex
        {
            get { return event_index_; }
            set { event_index_ = value; }
        }

        private bool accept_;
        public bool Accept
        {
            get { return accept_; }
            set { accept_ = value; }
        }

        public CGEventRequestAnswerPacket Clone() { return new CGEventRequestAnswerPacket(this); }

        public CGEventRequestAnswerPacket(CGEventRequestAnswerPacket other) : this()
        {
            event_index_ = other.event_index_;
            accept_ = other.accept_;
        }

        public override bool Equals(object other) { return Equals(other as CGEventRequestAnswerPacket); }
        
        public bool Equals(CGEventRequestAnswerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGEventRequestAnswerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
