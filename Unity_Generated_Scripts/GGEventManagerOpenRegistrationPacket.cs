// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGEventManagerOpenRegistrationPacket : IMessage<GGEventManagerOpenRegistrationPacket>
    {
        private static readonly MessageParser<GGEventManagerOpenRegistrationPacket> _parser = new MessageParser<GGEventManagerOpenRegistrationPacket>(() => new GGEventManagerOpenRegistrationPacket());
        
        public static MessageParser<GGEventManagerOpenRegistrationPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGEventManagerOpenRegistrationPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint event_index_;
        public uint EventIndex
        {
            get { return event_index_; }
            set { event_index_ = value; }
        }

        public GGEventManagerOpenRegistrationPacket Clone() { return new GGEventManagerOpenRegistrationPacket(this); }

        public GGEventManagerOpenRegistrationPacket(GGEventManagerOpenRegistrationPacket other) : this()
        {
            event_index_ = other.event_index_;
        }

        public override bool Equals(object other) { return Equals(other as GGEventManagerOpenRegistrationPacket); }
        
        public bool Equals(GGEventManagerOpenRegistrationPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGEventManagerOpenRegistrationPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
