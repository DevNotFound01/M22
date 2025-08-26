// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionBuyItemPacket : IMessage<CGAuctionBuyItemPacket>
    {
        private static readonly MessageParser<CGAuctionBuyItemPacket> _parser = new MessageParser<CGAuctionBuyItemPacket>(() => new CGAuctionBuyItemPacket());
        
        public static MessageParser<CGAuctionBuyItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionBuyItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        private ulong price_;
        public ulong Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        public CGAuctionBuyItemPacket Clone() { return new CGAuctionBuyItemPacket(this); }

        public CGAuctionBuyItemPacket(CGAuctionBuyItemPacket other) : this()
        {
            item_id_ = other.item_id_;
            price_ = other.price_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionBuyItemPacket); }
        
        public bool Equals(CGAuctionBuyItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionBuyItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
