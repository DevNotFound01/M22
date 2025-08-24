// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildLadderPacket : IMessage<DGGuildLadderPacket>
    {
        private static readonly MessageParser<DGGuildLadderPacket> _parser = new MessageParser<DGGuildLadderPacket>(() => new DGGuildLadderPacket());
        
        public static MessageParser<DGGuildLadderPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildLadderPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int ladder_point_;
        public int LadderPoint
        {
            get { return ladder_point_; }
            set { ladder_point_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> wins_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Wins { get { return wins_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<int> draws_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Draws { get { return draws_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<int> losses_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Losses { get { return losses_; } }

        public DGGuildLadderPacket Clone() { return new DGGuildLadderPacket(this); }

        public DGGuildLadderPacket(DGGuildLadderPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            ladder_point_ = other.ladder_point_;
            wins_.Add(other.wins_);
            draws_.Add(other.draws_);
            losses_.Add(other.losses_);
        }

        public override bool Equals(object other) { return Equals(other as DGGuildLadderPacket); }
        
        public bool Equals(DGGuildLadderPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildLadderPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
