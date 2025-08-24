// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGEventManagerCloseRegistrationPacket : IMessage<GGEventManagerCloseRegistrationPacket>
    {
        private static readonly MessageParser<GGEventManagerCloseRegistrationPacket> _parser = new MessageParser<GGEventManagerCloseRegistrationPacket>(() => new GGEventManagerCloseRegistrationPacket());
        
        public static MessageParser<GGEventManagerCloseRegistrationPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGEventManagerCloseRegistrationPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool clear_event_index_;
        public bool ClearEventIndex
        {
            get { return clear_event_index_; }
            set { clear_event_index_ = value; }
        }

        public GGEventManagerCloseRegistrationPacket Clone() { return new GGEventManagerCloseRegistrationPacket(this); }

        public GGEventManagerCloseRegistrationPacket(GGEventManagerCloseRegistrationPacket other) : this()
        {
            clear_event_index_ = other.clear_event_index_;
        }

        public override bool Equals(object other) { return Equals(other as GGEventManagerCloseRegistrationPacket); }
        
        public bool Equals(GGEventManagerCloseRegistrationPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGEventManagerCloseRegistrationPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
