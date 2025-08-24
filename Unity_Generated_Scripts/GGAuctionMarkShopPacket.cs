// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionMarkShopPacket : IMessage<GGAuctionMarkShopPacket>
    {
        private static readonly MessageParser<GGAuctionMarkShopPacket> _parser = new MessageParser<GGAuctionMarkShopPacket>(() => new GGAuctionMarkShopPacket());
        
        public static MessageParser<GGAuctionMarkShopPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionMarkShopPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        public GGAuctionMarkShopPacket Clone() { return new GGAuctionMarkShopPacket(this); }

        public GGAuctionMarkShopPacket(GGAuctionMarkShopPacket other) : this()
        {
            pid_ = other.pid_;
            item_id_ = other.item_id_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionMarkShopPacket); }
        
        public bool Equals(GGAuctionMarkShopPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionMarkShopPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
