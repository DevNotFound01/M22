// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopClosePacket : IMessage<GGAuctionShopClosePacket>
    {
        private static readonly MessageParser<GGAuctionShopClosePacket> _parser = new MessageParser<GGAuctionShopClosePacket>(() => new GGAuctionShopClosePacket());
        
        public static MessageParser<GGAuctionShopClosePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopClosePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        public GGAuctionShopClosePacket Clone() { return new GGAuctionShopClosePacket(this); }

        public GGAuctionShopClosePacket(GGAuctionShopClosePacket other) : this()
        {
            player_id_ = other.player_id_;
            map_index_ = other.map_index_;
            channel_ = other.channel_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopClosePacket); }
        
        public bool Equals(GGAuctionShopClosePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopClosePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
