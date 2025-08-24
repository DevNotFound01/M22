// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopRequestShowPacket : IMessage<GGAuctionShopRequestShowPacket>
    {
        private static readonly MessageParser<GGAuctionShopRequestShowPacket> _parser = new MessageParser<GGAuctionShopRequestShowPacket>(() => new GGAuctionShopRequestShowPacket());
        
        public static MessageParser<GGAuctionShopRequestShowPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopRequestShowPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GGAuctionShopRequestShowPacket Clone() { return new GGAuctionShopRequestShowPacket(this); }

        public GGAuctionShopRequestShowPacket(GGAuctionShopRequestShowPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopRequestShowPacket); }
        
        public bool Equals(GGAuctionShopRequestShowPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopRequestShowPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
