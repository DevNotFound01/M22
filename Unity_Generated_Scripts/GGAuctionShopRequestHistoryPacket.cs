// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopRequestHistoryPacket : IMessage<GGAuctionShopRequestHistoryPacket>
    {
        private static readonly MessageParser<GGAuctionShopRequestHistoryPacket> _parser = new MessageParser<GGAuctionShopRequestHistoryPacket>(() => new GGAuctionShopRequestHistoryPacket());
        
        public static MessageParser<GGAuctionShopRequestHistoryPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopRequestHistoryPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

        public GGAuctionShopRequestHistoryPacket Clone() { return new GGAuctionShopRequestHistoryPacket(this); }

        public GGAuctionShopRequestHistoryPacket(GGAuctionShopRequestHistoryPacket other) : this()
        {
            player_id_ = other.player_id_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopRequestHistoryPacket); }
        
        public bool Equals(GGAuctionShopRequestHistoryPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopRequestHistoryPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
