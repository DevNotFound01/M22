// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopRenewPacket : IMessage<GGAuctionShopRenewPacket>
    {
        private static readonly MessageParser<GGAuctionShopRenewPacket> _parser = new MessageParser<GGAuctionShopRenewPacket>(() => new GGAuctionShopRenewPacket());
        
        public static MessageParser<GGAuctionShopRenewPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopRenewPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

        private uint timeout_;
        public uint Timeout
        {
            get { return timeout_; }
            set { timeout_ = value; }
        }

        public GGAuctionShopRenewPacket Clone() { return new GGAuctionShopRenewPacket(this); }

        public GGAuctionShopRenewPacket(GGAuctionShopRenewPacket other) : this()
        {
            player_id_ = other.player_id_;
            timeout_ = other.timeout_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopRenewPacket); }
        
        public bool Equals(GGAuctionShopRenewPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopRenewPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
