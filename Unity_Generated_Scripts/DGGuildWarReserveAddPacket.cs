// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildWarReserveAddPacket : IMessage<DGGuildWarReserveAddPacket>
    {
        private static readonly MessageParser<DGGuildWarReserveAddPacket> _parser = new MessageParser<DGGuildWarReserveAddPacket>(() => new DGGuildWarReserveAddPacket());
        
        public static MessageParser<DGGuildWarReserveAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildWarReserveAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private uint guild_from_;
        public uint GuildFrom
        {
            get { return guild_from_; }
            set { guild_from_ = value; }
        }

        private uint guild_to_;
        public uint GuildTo
        {
            get { return guild_to_; }
            set { guild_to_ = value; }
        }

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private int war_price_;
        public int WarPrice
        {
            get { return war_price_; }
            set { war_price_ = value; }
        }

        private int initial_score_;
        public int InitialScore
        {
            get { return initial_score_; }
            set { initial_score_ = value; }
        }

        private bool started_;
        public bool Started
        {
            get { return started_; }
            set { started_ = value; }
        }

        private uint bet_from_;
        public uint BetFrom
        {
            get { return bet_from_; }
            set { bet_from_ = value; }
        }

        private uint bet_to_;
        public uint BetTo
        {
            get { return bet_to_; }
            set { bet_to_ = value; }
        }

        private int power_from_;
        public int PowerFrom
        {
            get { return power_from_; }
            set { power_from_ = value; }
        }

        private int power_to_;
        public int PowerTo
        {
            get { return power_to_; }
            set { power_to_ = value; }
        }

        private int handicap_;
        public int Handicap
        {
            get { return handicap_; }
            set { handicap_ = value; }
        }

        public DGGuildWarReserveAddPacket Clone() { return new DGGuildWarReserveAddPacket(this); }

        public DGGuildWarReserveAddPacket(DGGuildWarReserveAddPacket other) : this()
        {
            id_ = other.id_;
            guild_from_ = other.guild_from_;
            guild_to_ = other.guild_to_;
            time_ = other.time_;
            type_ = other.type_;
            war_price_ = other.war_price_;
            initial_score_ = other.initial_score_;
            started_ = other.started_;
            bet_from_ = other.bet_from_;
            bet_to_ = other.bet_to_;
            power_from_ = other.power_from_;
            power_to_ = other.power_to_;
            handicap_ = other.handicap_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildWarReserveAddPacket); }
        
        public bool Equals(DGGuildWarReserveAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildWarReserveAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
