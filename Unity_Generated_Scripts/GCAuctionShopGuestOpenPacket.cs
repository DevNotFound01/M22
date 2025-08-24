// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionShopGuestOpenPacket : IMessage<GCAuctionShopGuestOpenPacket>
    {
        private static readonly MessageParser<GCAuctionShopGuestOpenPacket> _parser = new MessageParser<GCAuctionShopGuestOpenPacket>(() => new GCAuctionShopGuestOpenPacket());
        
        public static MessageParser<GCAuctionShopGuestOpenPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionShopGuestOpenPacket() { OnConstruction(); }

        partial void OnConstruction();

        private string name_;
        public string Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> items_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Items { get { return items_; } }

        public GCAuctionShopGuestOpenPacket Clone() { return new GCAuctionShopGuestOpenPacket(this); }

        public GCAuctionShopGuestOpenPacket(GCAuctionShopGuestOpenPacket other) : this()
        {
            name_ = other.name_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionShopGuestOpenPacket); }
        
        public bool Equals(GCAuctionShopGuestOpenPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionShopGuestOpenPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
