// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TCombatZoneRankingPlayer : IMessage<TCombatZoneRankingPlayer>
    {
        private static readonly MessageParser<TCombatZoneRankingPlayer> _parser = new MessageParser<TCombatZoneRankingPlayer>(() => new TCombatZoneRankingPlayer());
        
        public static MessageParser<TCombatZoneRankingPlayer> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TCombatZoneRankingPlayer() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private uint points_;
        public uint Points
        {
            get { return points_; }
            set { points_ = value; }
        }

        private uint rank_;
        public uint Rank
        {
            get { return rank_; }
            set { rank_ = value; }
        }

        public TCombatZoneRankingPlayer Clone() { return new TCombatZoneRankingPlayer(this); }

        public TCombatZoneRankingPlayer(TCombatZoneRankingPlayer other) : this()
        {
            name_ = other.name_;
            empire_ = other.empire_;
            points_ = other.points_;
            rank_ = other.rank_;
        }

        public override bool Equals(object other) { return Equals(other as TCombatZoneRankingPlayer); }
        
        public bool Equals(TCombatZoneRankingPlayer other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TCombatZoneRankingPlayer other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
