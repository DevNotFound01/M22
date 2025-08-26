// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopDespawnPacket : IMessage<GGAuctionShopDespawnPacket>
    {
        private static readonly MessageParser<GGAuctionShopDespawnPacket> _parser = new MessageParser<GGAuctionShopDespawnPacket>(() => new GGAuctionShopDespawnPacket());
        
        public static MessageParser<GGAuctionShopDespawnPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopDespawnPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint owner_id_;
        public uint OwnerId
        {
            get { return owner_id_; }
            set { owner_id_ = value; }
        }

        public GGAuctionShopDespawnPacket Clone() { return new GGAuctionShopDespawnPacket(this); }

        public GGAuctionShopDespawnPacket(GGAuctionShopDespawnPacket other) : this()
        {
            owner_id_ = other.owner_id_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopDespawnPacket); }
        
        public bool Equals(GGAuctionShopDespawnPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopDespawnPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
