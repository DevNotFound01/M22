// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionShopTakeGoldPacket : IMessage<CGAuctionShopTakeGoldPacket>
    {
        private static readonly MessageParser<CGAuctionShopTakeGoldPacket> _parser = new MessageParser<CGAuctionShopTakeGoldPacket>(() => new CGAuctionShopTakeGoldPacket());
        
        public static MessageParser<CGAuctionShopTakeGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionShopTakeGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public CGAuctionShopTakeGoldPacket Clone() { return new CGAuctionShopTakeGoldPacket(this); }

        public CGAuctionShopTakeGoldPacket(CGAuctionShopTakeGoldPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionShopTakeGoldPacket); }
        
        public bool Equals(CGAuctionShopTakeGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionShopTakeGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
