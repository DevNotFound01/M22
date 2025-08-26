// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGSafeboxCheckoutPacket : IMessage<CGSafeboxCheckoutPacket>
    {
        private static readonly MessageParser<CGSafeboxCheckoutPacket> _parser = new MessageParser<CGSafeboxCheckoutPacket>(() => new CGSafeboxCheckoutPacket());
        
        public static MessageParser<CGSafeboxCheckoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGSafeboxCheckoutPacket() { OnConstruction(); }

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

        private bool is_mall_;
        public bool IsMall
        {
            get { return is_mall_; }
            set { is_mall_ = value; }
        }

        public CGSafeboxCheckoutPacket Clone() { return new CGSafeboxCheckoutPacket(this); }

        public CGSafeboxCheckoutPacket(CGSafeboxCheckoutPacket other) : this()
        {
            safebox_pos_ = other.safebox_pos_;
            inventory_pos_ = other.inventory_pos_;
            is_mall_ = other.is_mall_;
        }

        public override bool Equals(object other) { return Equals(other as CGSafeboxCheckoutPacket); }
        
        public bool Equals(CGSafeboxCheckoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGSafeboxCheckoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
