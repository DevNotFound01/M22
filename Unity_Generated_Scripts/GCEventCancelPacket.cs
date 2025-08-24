// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCEventCancelPacket : IMessage<GCEventCancelPacket>
    {
        private static readonly MessageParser<GCEventCancelPacket> _parser = new MessageParser<GCEventCancelPacket>(() => new GCEventCancelPacket());
        
        public static MessageParser<GCEventCancelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCEventCancelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint event_index_;
        public uint EventIndex
        {
            get { return event_index_; }
            set { event_index_ = value; }
        }

        public GCEventCancelPacket Clone() { return new GCEventCancelPacket(this); }

        public GCEventCancelPacket(GCEventCancelPacket other) : this()
        {
            event_index_ = other.event_index_;
        }

        public override bool Equals(object other) { return Equals(other as GCEventCancelPacket); }
        
        public bool Equals(GCEventCancelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCEventCancelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
