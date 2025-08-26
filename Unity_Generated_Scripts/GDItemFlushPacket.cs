// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDItemFlushPacket : IMessage<GDItemFlushPacket>
    {
        private static readonly MessageParser<GDItemFlushPacket> _parser = new MessageParser<GDItemFlushPacket>(() => new GDItemFlushPacket());
        
        public static MessageParser<GDItemFlushPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDItemFlushPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        public GDItemFlushPacket Clone() { return new GDItemFlushPacket(this); }

        public GDItemFlushPacket(GDItemFlushPacket other) : this()
        {
            item_id_ = other.item_id_;
        }

        public override bool Equals(object other) { return Equals(other as GDItemFlushPacket); }
        
        public bool Equals(GDItemFlushPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDItemFlushPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
