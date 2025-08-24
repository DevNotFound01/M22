// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionOwnedItemPacket : IMessage<GCAuctionOwnedItemPacket>
    {
        private static readonly MessageParser<GCAuctionOwnedItemPacket> _parser = new MessageParser<GCAuctionOwnedItemPacket>(() => new GCAuctionOwnedItemPacket());
        
        public static MessageParser<GCAuctionOwnedItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionOwnedItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TShopItemTable item_;
        public TShopItemTable Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        public GCAuctionOwnedItemPacket Clone() { return new GCAuctionOwnedItemPacket(this); }

        public GCAuctionOwnedItemPacket(GCAuctionOwnedItemPacket other) : this()
        {
            item_ = other.item_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionOwnedItemPacket); }
        
        public bool Equals(GCAuctionOwnedItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionOwnedItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
