// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TBuildingLand : IMessage<TBuildingLand>
    {
        private static readonly MessageParser<TBuildingLand> _parser = new MessageParser<TBuildingLand>(() => new TBuildingLand());
        
        public static MessageParser<TBuildingLand> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TBuildingLand() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private int x_;
        public int X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private int y_;
        public int Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        private uint width_;
        public uint Width
        {
            get { return width_; }
            set { width_ = value; }
        }

        private uint height_;
        public uint Height
        {
            get { return height_; }
            set { height_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint guild_level_limit_;
        public uint GuildLevelLimit
        {
            get { return guild_level_limit_; }
            set { guild_level_limit_ = value; }
        }

        private long price_;
        public long Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        public TBuildingLand Clone() { return new TBuildingLand(this); }

        public TBuildingLand(TBuildingLand other) : this()
        {
            id_ = other.id_;
            map_index_ = other.map_index_;
            x_ = other.x_;
            y_ = other.y_;
            width_ = other.width_;
            height_ = other.height_;
            guild_id_ = other.guild_id_;
            guild_level_limit_ = other.guild_level_limit_;
            price_ = other.price_;
        }

        public override bool Equals(object other) { return Equals(other as TBuildingLand); }
        
        public bool Equals(TBuildingLand other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TBuildingLand other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
