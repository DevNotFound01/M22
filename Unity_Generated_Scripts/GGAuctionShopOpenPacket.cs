// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionShopOpenPacket : IMessage<GGAuctionShopOpenPacket>
    {
        private static readonly MessageParser<GGAuctionShopOpenPacket> _parser = new MessageParser<GGAuctionShopOpenPacket>(() => new GGAuctionShopOpenPacket());
        
        public static MessageParser<GGAuctionShopOpenPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionShopOpenPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint owner_id_;
        public uint OwnerId
        {
            get { return owner_id_; }
            set { owner_id_ = value; }
        }

        private string owner_name_;
        public string OwnerName
        {
            get { return owner_name_; }
            set { owner_name_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint style_;
        public uint Style
        {
            get { return style_; }
            set { style_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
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

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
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

        private uint timeout_;
        public uint Timeout
        {
            get { return timeout_; }
            set { timeout_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> items_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Items { get { return items_; } }

        public GGAuctionShopOpenPacket Clone() { return new GGAuctionShopOpenPacket(this); }

        public GGAuctionShopOpenPacket(GGAuctionShopOpenPacket other) : this()
        {
            owner_id_ = other.owner_id_;
            owner_name_ = other.owner_name_;
            name_ = other.name_;
            style_ = other.style_;
            vnum_ = other.vnum_;
            color_red_ = other.color_red_;
            color_green_ = other.color_green_;
            color_blue_ = other.color_blue_;
            channel_ = other.channel_;
            map_index_ = other.map_index_;
            x_ = other.x_;
            y_ = other.y_;
            timeout_ = other.timeout_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionShopOpenPacket); }
        
        public bool Equals(GGAuctionShopOpenPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionShopOpenPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
