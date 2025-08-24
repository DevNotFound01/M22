// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGSpawnMobTimedPacket : IMessage<DGSpawnMobTimedPacket>
    {
        private static readonly MessageParser<DGSpawnMobTimedPacket> _parser = new MessageParser<DGSpawnMobTimedPacket>(() => new DGSpawnMobTimedPacket());
        
        public static MessageParser<DGSpawnMobTimedPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGSpawnMobTimedPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint mob_vnum_;
        public uint MobVnum
        {
            get { return mob_vnum_; }
            set { mob_vnum_ = value; }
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

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private int target_time_;
        public int TargetTime
        {
            get { return target_time_; }
            set { target_time_ = value; }
        }

        private int despawn_time_;
        public int DespawnTime
        {
            get { return despawn_time_; }
            set { despawn_time_ = value; }
        }

        public DGSpawnMobTimedPacket Clone() { return new DGSpawnMobTimedPacket(this); }

        public DGSpawnMobTimedPacket(DGSpawnMobTimedPacket other) : this()
        {
            mob_vnum_ = other.mob_vnum_;
            map_index_ = other.map_index_;
            x_ = other.x_;
            y_ = other.y_;
            channel_ = other.channel_;
            target_time_ = other.target_time_;
            despawn_time_ = other.despawn_time_;
        }

        public override bool Equals(object other) { return Equals(other as DGSpawnMobTimedPacket); }
        
        public bool Equals(DGSpawnMobTimedPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGSpawnMobTimedPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
