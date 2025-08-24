// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCExchangeItemDelPacket : IMessage<GCExchangeItemDelPacket>
    {
        private static readonly MessageParser<GCExchangeItemDelPacket> _parser = new MessageParser<GCExchangeItemDelPacket>(() => new GCExchangeItemDelPacket());
        
        public static MessageParser<GCExchangeItemDelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCExchangeItemDelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint display_pos_;
        public uint DisplayPos
        {
            get { return display_pos_; }
            set { display_pos_ = value; }
        }

        private TItemPos inventory_pos_;
        public TItemPos InventoryPos
        {
            get { return inventory_pos_; }
            set { inventory_pos_ = value; }
        }

        private bool is_me_;
        public bool IsMe
        {
            get { return is_me_; }
            set { is_me_ = value; }
        }

        public GCExchangeItemDelPacket Clone() { return new GCExchangeItemDelPacket(this); }

        public GCExchangeItemDelPacket(GCExchangeItemDelPacket other) : this()
        {
            display_pos_ = other.display_pos_;
            inventory_pos_ = other.inventory_pos_;
            is_me_ = other.is_me_;
        }

        public override bool Equals(object other) { return Equals(other as GCExchangeItemDelPacket); }
        
        public bool Equals(GCExchangeItemDelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCExchangeItemDelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
