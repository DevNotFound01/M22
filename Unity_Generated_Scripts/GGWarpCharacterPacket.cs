// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGWarpCharacterPacket : IMessage<GGWarpCharacterPacket>
    {
        private static readonly MessageParser<GGWarpCharacterPacket> _parser = new MessageParser<GGWarpCharacterPacket>(() => new GGWarpCharacterPacket());
        
        public static MessageParser<GGWarpCharacterPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGWarpCharacterPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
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

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private uint target_pid_;
        public uint TargetPid
        {
            get { return target_pid_; }
            set { target_pid_ = value; }
        }

        public GGWarpCharacterPacket Clone() { return new GGWarpCharacterPacket(this); }

        public GGWarpCharacterPacket(GGWarpCharacterPacket other) : this()
        {
            pid_ = other.pid_;
            x_ = other.x_;
            y_ = other.y_;
            map_index_ = other.map_index_;
            target_pid_ = other.target_pid_;
        }

        public override bool Equals(object other) { return Equals(other as GGWarpCharacterPacket); }
        
        public bool Equals(GGWarpCharacterPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGWarpCharacterPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
