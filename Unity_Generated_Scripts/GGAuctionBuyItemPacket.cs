// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionBuyItemPacket : IMessage<GGAuctionBuyItemPacket>
    {
        private static readonly MessageParser<GGAuctionBuyItemPacket> _parser = new MessageParser<GGAuctionBuyItemPacket>(() => new GGAuctionBuyItemPacket());
        
        public static MessageParser<GGAuctionBuyItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionBuyItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private string player_name_;
        public string PlayerName
        {
            get { return player_name_; }
            set { player_name_ = value; }
        }

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        private ulong paid_gold_;
        public ulong PaidGold
        {
            get { return paid_gold_; }
            set { paid_gold_ = value; }
        }

        public GGAuctionBuyItemPacket Clone() { return new GGAuctionBuyItemPacket(this); }

        public GGAuctionBuyItemPacket(GGAuctionBuyItemPacket other) : this()
        {
            pid_ = other.pid_;
            player_name_ = other.player_name_;
            item_id_ = other.item_id_;
            paid_gold_ = other.paid_gold_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionBuyItemPacket); }
        
        public bool Equals(GGAuctionBuyItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionBuyItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
