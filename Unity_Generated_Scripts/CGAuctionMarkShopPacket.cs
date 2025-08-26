// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionMarkShopPacket : IMessage<CGAuctionMarkShopPacket>
    {
        private static readonly MessageParser<CGAuctionMarkShopPacket> _parser = new MessageParser<CGAuctionMarkShopPacket>(() => new CGAuctionMarkShopPacket());
        
        public static MessageParser<CGAuctionMarkShopPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionMarkShopPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        public CGAuctionMarkShopPacket Clone() { return new CGAuctionMarkShopPacket(this); }

        public CGAuctionMarkShopPacket(CGAuctionMarkShopPacket other) : this()
        {
            item_id_ = other.item_id_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionMarkShopPacket); }
        
        public bool Equals(CGAuctionMarkShopPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionMarkShopPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
