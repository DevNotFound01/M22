// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildWarScorePacket : IMessage<DGGuildWarScorePacket>
    {
        private static readonly MessageParser<DGGuildWarScorePacket> _parser = new MessageParser<DGGuildWarScorePacket>(() => new DGGuildWarScorePacket());
        
        public static MessageParser<DGGuildWarScorePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildWarScorePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_gain_point_;
        public uint GuildGainPoint
        {
            get { return guild_gain_point_; }
            set { guild_gain_point_ = value; }
        }

        private uint guild_opponent_;
        public uint GuildOpponent
        {
            get { return guild_opponent_; }
            set { guild_opponent_ = value; }
        }

        private int score_;
        public int Score
        {
            get { return score_; }
            set { score_ = value; }
        }

        private int bet_score_;
        public int BetScore
        {
            get { return bet_score_; }
            set { bet_score_ = value; }
        }

        public DGGuildWarScorePacket Clone() { return new DGGuildWarScorePacket(this); }

        public DGGuildWarScorePacket(DGGuildWarScorePacket other) : this()
        {
            guild_gain_point_ = other.guild_gain_point_;
            guild_opponent_ = other.guild_opponent_;
            score_ = other.score_;
            bet_score_ = other.bet_score_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildWarScorePacket); }
        
        public bool Equals(DGGuildWarScorePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildWarScorePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
