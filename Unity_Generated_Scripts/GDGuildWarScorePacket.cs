// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildWarScorePacket : IMessage<GDGuildWarScorePacket>
    {
        private static readonly MessageParser<GDGuildWarScorePacket> _parser = new MessageParser<GDGuildWarScorePacket>(() => new GDGuildWarScorePacket());
        
        public static MessageParser<GDGuildWarScorePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildWarScorePacket() { OnConstruction(); }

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

        public GDGuildWarScorePacket Clone() { return new GDGuildWarScorePacket(this); }

        public GDGuildWarScorePacket(GDGuildWarScorePacket other) : this()
        {
            guild_gain_point_ = other.guild_gain_point_;
            guild_opponent_ = other.guild_opponent_;
            score_ = other.score_;
            bet_score_ = other.bet_score_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildWarScorePacket); }
        
        public bool Equals(GDGuildWarScorePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildWarScorePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
