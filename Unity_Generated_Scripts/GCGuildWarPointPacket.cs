// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildWarPointPacket : IMessage<GCGuildWarPointPacket>
    {
        private static readonly MessageParser<GCGuildWarPointPacket> _parser = new MessageParser<GCGuildWarPointPacket>(() => new GCGuildWarPointPacket());
        
        public static MessageParser<GCGuildWarPointPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildWarPointPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint gain_guild_id_;
        public uint GainGuildId
        {
            get { return gain_guild_id_; }
            set { gain_guild_id_ = value; }
        }

        private uint opponent_guild_id_;
        public uint OpponentGuildId
        {
            get { return opponent_guild_id_; }
            set { opponent_guild_id_ = value; }
        }

        private int point_;
        public int Point
        {
            get { return point_; }
            set { point_ = value; }
        }

        public GCGuildWarPointPacket Clone() { return new GCGuildWarPointPacket(this); }

        public GCGuildWarPointPacket(GCGuildWarPointPacket other) : this()
        {
            gain_guild_id_ = other.gain_guild_id_;
            opponent_guild_id_ = other.opponent_guild_id_;
            point_ = other.point_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildWarPointPacket); }
        
        public bool Equals(GCGuildWarPointPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildWarPointPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
