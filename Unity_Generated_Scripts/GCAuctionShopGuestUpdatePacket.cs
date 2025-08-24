// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionShopGuestUpdatePacket : IMessage<GCAuctionShopGuestUpdatePacket>
    {
        private static readonly MessageParser<GCAuctionShopGuestUpdatePacket> _parser = new MessageParser<GCAuctionShopGuestUpdatePacket>(() => new GCAuctionShopGuestUpdatePacket());
        
        public static MessageParser<GCAuctionShopGuestUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionShopGuestUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemData item_;
        public TItemData Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        public GCAuctionShopGuestUpdatePacket Clone() { return new GCAuctionShopGuestUpdatePacket(this); }

        public GCAuctionShopGuestUpdatePacket(GCAuctionShopGuestUpdatePacket other) : this()
        {
            item_ = other.item_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionShopGuestUpdatePacket); }
        
        public bool Equals(GCAuctionShopGuestUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionShopGuestUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
