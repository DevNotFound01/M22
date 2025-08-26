// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopViewPacket : IMessage<GGAuctionShopViewPacket>
    {
        private static readonly MessageParser<GGAuctionShopViewPacket> _parser = new MessageParser<GGAuctionShopViewPacket>(() => new GGAuctionShopViewPacket());
        
        public static MessageParser<GGAuctionShopViewPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopViewPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

        private uint owner_id_;
        public uint OwnerId
        {
            get { return owner_id_; }
            set { owner_id_ = value; }
        }

        public GGAuctionShopViewPacket Clone() { return new GGAuctionShopViewPacket(this); }

        public GGAuctionShopViewPacket(GGAuctionShopViewPacket other) : this()
        {
            player_id_ = other.player_id_;
            owner_id_ = other.owner_id_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopViewPacket); }
        
        public bool Equals(GGAuctionShopViewPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopViewPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
