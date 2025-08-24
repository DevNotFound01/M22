// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCEventRequestPacket : IMessage<GCEventRequestPacket>
    {
        private static readonly MessageParser<GCEventRequestPacket> _parser = new MessageParser<GCEventRequestPacket>(() => new GCEventRequestPacket());
        
        public static MessageParser<GCEventRequestPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCEventRequestPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint event_index_;
        public uint EventIndex
        {
            get { return event_index_; }
            set { event_index_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private Google.Protobuf.ByteString desc_;
        public Google.Protobuf.ByteString Desc
        {
            get { return desc_; }
            set { desc_ = value; }
        }

        public GCEventRequestPacket Clone() { return new GCEventRequestPacket(this); }

        public GCEventRequestPacket(GCEventRequestPacket other) : this()
        {
            event_index_ = other.event_index_;
            name_ = other.name_;
            desc_ = other.desc_;
        }

        public override bool Equals(object other) { return Equals(other as GCEventRequestPacket); }
        
        public bool Equals(GCEventRequestPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCEventRequestPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
