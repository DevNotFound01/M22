// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionTakeItemPacket : IMessage<CGAuctionTakeItemPacket>
    {
        private static readonly MessageParser<CGAuctionTakeItemPacket> _parser = new MessageParser<CGAuctionTakeItemPacket>(() => new CGAuctionTakeItemPacket());
        
        public static MessageParser<CGAuctionTakeItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionTakeItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        private uint inventory_pos_;
        public uint InventoryPos
        {
            get { return inventory_pos_; }
            set { inventory_pos_ = value; }
        }

        public CGAuctionTakeItemPacket Clone() { return new CGAuctionTakeItemPacket(this); }

        public CGAuctionTakeItemPacket(CGAuctionTakeItemPacket other) : this()
        {
            item_id_ = other.item_id_;
            inventory_pos_ = other.inventory_pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionTakeItemPacket); }
        
        public bool Equals(CGAuctionTakeItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionTakeItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
