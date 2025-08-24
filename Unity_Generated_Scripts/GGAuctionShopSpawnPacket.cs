// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopSpawnPacket : IMessage<GGAuctionShopSpawnPacket>
    {
        private static readonly MessageParser<GGAuctionShopSpawnPacket> _parser = new MessageParser<GGAuctionShopSpawnPacket>(() => new GGAuctionShopSpawnPacket());
        
        public static MessageParser<GGAuctionShopSpawnPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopSpawnPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private Google.Protobuf.ByteString owner_name_;
        public Google.Protobuf.ByteString OwnerName
        {
            get { return owner_name_; }
            set { owner_name_ = value; }
        }

        private uint owner_id_;
        public uint OwnerId
        {
            get { return owner_id_; }
            set { owner_id_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint style_;
        public uint Style
        {
            get { return style_; }
            set { style_ = value; }
        }

        private float color_red_;
        public float ColorRed
        {
            get { return color_red_; }
            set { color_red_ = value; }
        }

        private float color_green_;
        public float ColorGreen
        {
            get { return color_green_; }
            set { color_green_ = value; }
        }

        private float color_blue_;
        public float ColorBlue
        {
            get { return color_blue_; }
            set { color_blue_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private uint x_;
        public uint X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private uint y_;
        public uint Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        public GGAuctionShopSpawnPacket Clone() { return new GGAuctionShopSpawnPacket(this); }

        public GGAuctionShopSpawnPacket(GGAuctionShopSpawnPacket other) : this()
        {
            name_ = other.name_;
            owner_name_ = other.owner_name_;
            owner_id_ = other.owner_id_;
            vnum_ = other.vnum_;
            style_ = other.style_;
            color_red_ = other.color_red_;
            color_green_ = other.color_green_;
            color_blue_ = other.color_blue_;
            map_index_ = other.map_index_;
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopSpawnPacket); }
        
        public bool Equals(GGAuctionShopSpawnPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopSpawnPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
