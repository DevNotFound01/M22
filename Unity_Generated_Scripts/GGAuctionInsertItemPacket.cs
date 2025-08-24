// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionInsertItemPacket : IMessage<GGAuctionInsertItemPacket>
    {
        private static readonly MessageParser<GGAuctionInsertItemPacket> _parser = new MessageParser<GGAuctionInsertItemPacket>(() => new GGAuctionInsertItemPacket());
        
        public static MessageParser<GGAuctionInsertItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionInsertItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TShopItemTable item_;
        public TShopItemTable Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        public GGAuctionInsertItemPacket Clone() { return new GGAuctionInsertItemPacket(this); }

        public GGAuctionInsertItemPacket(GGAuctionInsertItemPacket other) : this()
        {
            item_ = other.item_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionInsertItemPacket); }
        
        public bool Equals(GGAuctionInsertItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionInsertItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
