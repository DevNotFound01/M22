// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionShopOpenPacket : IMessage<CGAuctionShopOpenPacket>
    {
        private static readonly MessageParser<CGAuctionShopOpenPacket> _parser = new MessageParser<CGAuctionShopOpenPacket>(() => new CGAuctionShopOpenPacket());
        
        public static MessageParser<CGAuctionShopOpenPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionShopOpenPacket() { OnConstruction(); }

        partial void OnConstruction();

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

        private uint model_;
        public uint Model
        {
            get { return model_; }
            set { model_ = value; }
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

        private readonly Google.Protobuf.Collections.RepeatedField<TShopItemTable> items_ = new Google.Protobuf.Collections.RepeatedField<TShopItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopItemTable> Items { get { return items_; } }

        public CGAuctionShopOpenPacket Clone() { return new CGAuctionShopOpenPacket(this); }

        public CGAuctionShopOpenPacket(CGAuctionShopOpenPacket other) : this()
        {
            name_ = other.name_;
            style_ = other.style_;
            model_ = other.model_;
            color_red_ = other.color_red_;
            color_green_ = other.color_green_;
            color_blue_ = other.color_blue_;
            x_ = other.x_;
            y_ = other.y_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionShopOpenPacket); }
        
        public bool Equals(CGAuctionShopOpenPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionShopOpenPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
