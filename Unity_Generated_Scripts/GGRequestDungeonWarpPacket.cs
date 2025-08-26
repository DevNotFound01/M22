// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGRequestDungeonWarpPacket : IMessage<GGRequestDungeonWarpPacket>
    {
        private static readonly MessageParser<GGRequestDungeonWarpPacket> _parser = new MessageParser<GGRequestDungeonWarpPacket>(() => new GGRequestDungeonWarpPacket());
        
        public static MessageParser<GGRequestDungeonWarpPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGRequestDungeonWarpPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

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

        private uint dest_x_;
        public uint DestX
        {
            get { return dest_x_; }
            set { dest_x_ = value; }
        }

        private uint dest_y_;
        public uint DestY
        {
            get { return dest_y_; }
            set { dest_y_ = value; }
        }

        public GGRequestDungeonWarpPacket Clone() { return new GGRequestDungeonWarpPacket(this); }

        public GGRequestDungeonWarpPacket(GGRequestDungeonWarpPacket other) : this()
        {
            type_ = other.type_;
            player_id_ = other.player_id_;
            map_index_ = other.map_index_;
            dest_x_ = other.dest_x_;
            dest_y_ = other.dest_y_;
        }

        public override bool Equals(object other) { return Equals(other as GGRequestDungeonWarpPacket); }
        
        public bool Equals(GGRequestDungeonWarpPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGRequestDungeonWarpPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
