// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCQuickslotAddPacket : IMessage<GCQuickslotAddPacket>
    {
        private static readonly MessageParser<GCQuickslotAddPacket> _parser = new MessageParser<GCQuickslotAddPacket>(() => new GCQuickslotAddPacket());
        
        public static MessageParser<GCQuickslotAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCQuickslotAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        private TQuickslot slot_;
        public TQuickslot Slot
        {
            get { return slot_; }
            set { slot_ = value; }
        }

        public GCQuickslotAddPacket Clone() { return new GCQuickslotAddPacket(this); }

        public GCQuickslotAddPacket(GCQuickslotAddPacket other) : this()
        {
            pos_ = other.pos_;
            slot_ = other.slot_;
        }

        public override bool Equals(object other) { return Equals(other as GCQuickslotAddPacket); }
        
        public bool Equals(GCQuickslotAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCQuickslotAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
