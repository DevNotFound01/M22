// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionTakeItemPacket : IMessage<GGAuctionTakeItemPacket>
    {
        private static readonly MessageParser<GGAuctionTakeItemPacket> _parser = new MessageParser<GGAuctionTakeItemPacket>(() => new GGAuctionTakeItemPacket());
        
        public static MessageParser<GGAuctionTakeItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionTakeItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint owner_id_;
        public uint OwnerId
        {
            get { return owner_id_; }
            set { owner_id_ = value; }
        }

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

        public GGAuctionTakeItemPacket Clone() { return new GGAuctionTakeItemPacket(this); }

        public GGAuctionTakeItemPacket(GGAuctionTakeItemPacket other) : this()
        {
            owner_id_ = other.owner_id_;
            item_id_ = other.item_id_;
            inventory_pos_ = other.inventory_pos_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionTakeItemPacket); }
        
        public bool Equals(GGAuctionTakeItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionTakeItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
