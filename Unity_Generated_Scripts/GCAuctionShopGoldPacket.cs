// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionShopGoldPacket : IMessage<GCAuctionShopGoldPacket>
    {
        private static readonly MessageParser<GCAuctionShopGoldPacket> _parser = new MessageParser<GCAuctionShopGoldPacket>(() => new GCAuctionShopGoldPacket());
        
        public static MessageParser<GCAuctionShopGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionShopGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GCAuctionShopGoldPacket Clone() { return new GCAuctionShopGoldPacket(this); }

        public GCAuctionShopGoldPacket(GCAuctionShopGoldPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionShopGoldPacket); }
        
        public bool Equals(GCAuctionShopGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionShopGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
