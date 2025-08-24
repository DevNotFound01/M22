// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildBattleStatsPacket : IMessage<GCGuildBattleStatsPacket>
    {
        private static readonly MessageParser<GCGuildBattleStatsPacket> _parser = new MessageParser<GCGuildBattleStatsPacket>(() => new GCGuildBattleStatsPacket());
        
        public static MessageParser<GCGuildBattleStatsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildBattleStatsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<int> wins_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Wins { get { return wins_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<int> draws_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Draws { get { return draws_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<int> losses_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Losses { get { return losses_; } }

        public GCGuildBattleStatsPacket Clone() { return new GCGuildBattleStatsPacket(this); }

        public GCGuildBattleStatsPacket(GCGuildBattleStatsPacket other) : this()
        {
            wins_.Add(other.wins_);
            draws_.Add(other.draws_);
            losses_.Add(other.losses_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildBattleStatsPacket); }
        
        public bool Equals(GCGuildBattleStatsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildBattleStatsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
