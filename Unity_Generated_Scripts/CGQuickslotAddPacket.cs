// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGQuickslotAddPacket : IMessage<CGQuickslotAddPacket>
    {
        private static readonly MessageParser<CGQuickslotAddPacket> _parser = new MessageParser<CGQuickslotAddPacket>(() => new CGQuickslotAddPacket());
        
        public static MessageParser<CGQuickslotAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGQuickslotAddPacket() { OnConstruction(); }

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

        public CGQuickslotAddPacket Clone() { return new CGQuickslotAddPacket(this); }

        public CGQuickslotAddPacket(CGQuickslotAddPacket other) : this()
        {
            pos_ = other.pos_;
            slot_ = other.slot_;
        }

        public override bool Equals(object other) { return Equals(other as CGQuickslotAddPacket); }
        
        public bool Equals(CGQuickslotAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGQuickslotAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
