// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopTakeGoldPacket : IMessage<GGAuctionShopTakeGoldPacket>
    {
        private static readonly MessageParser<GGAuctionShopTakeGoldPacket> _parser = new MessageParser<GGAuctionShopTakeGoldPacket>(() => new GGAuctionShopTakeGoldPacket());
        
        public static MessageParser<GGAuctionShopTakeGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopTakeGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint owner_id_;
        public uint OwnerId
        {
            get { return owner_id_; }
            set { owner_id_ = value; }
        }

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GGAuctionShopTakeGoldPacket Clone() { return new GGAuctionShopTakeGoldPacket(this); }

        public GGAuctionShopTakeGoldPacket(GGAuctionShopTakeGoldPacket other) : this()
        {
            owner_id_ = other.owner_id_;
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopTakeGoldPacket); }
        
        public bool Equals(GGAuctionShopTakeGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopTakeGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
