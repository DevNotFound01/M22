// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGSafeboxCheckinPacket : IMessage<CGSafeboxCheckinPacket>
    {
        private static readonly MessageParser<CGSafeboxCheckinPacket> _parser = new MessageParser<CGSafeboxCheckinPacket>(() => new CGSafeboxCheckinPacket());
        
        public static MessageParser<CGSafeboxCheckinPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGSafeboxCheckinPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint safebox_pos_;
        public uint SafeboxPos
        {
            get { return safebox_pos_; }
            set { safebox_pos_ = value; }
        }

        private TItemPos inventory_pos_;
        public TItemPos InventoryPos
        {
            get { return inventory_pos_; }
            set { inventory_pos_ = value; }
        }

        public CGSafeboxCheckinPacket Clone() { return new CGSafeboxCheckinPacket(this); }

        public CGSafeboxCheckinPacket(CGSafeboxCheckinPacket other) : this()
        {
            safebox_pos_ = other.safebox_pos_;
            inventory_pos_ = other.inventory_pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGSafeboxCheckinPacket); }
        
        public bool Equals(CGSafeboxCheckinPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGSafeboxCheckinPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
