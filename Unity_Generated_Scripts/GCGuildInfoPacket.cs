// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildInfoPacket : IMessage<GCGuildInfoPacket>
    {
        private static readonly MessageParser<GCGuildInfoPacket> _parser = new MessageParser<GCGuildInfoPacket>(() => new GCGuildInfoPacket());
        
        public static MessageParser<GCGuildInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint member_count_;
        public uint MemberCount
        {
            get { return member_count_; }
            set { member_count_ = value; }
        }

        private uint max_member_count_;
        public uint MaxMemberCount
        {
            get { return max_member_count_; }
            set { max_member_count_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint master_pid_;
        public uint MasterPid
        {
            get { return master_pid_; }
            set { master_pid_ = value; }
        }

        private uint exp_;
        public uint Exp
        {
            get { return exp_; }
            set { exp_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint gold_;
        public uint Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private bool has_land_;
        public bool HasLand
        {
            get { return has_land_; }
            set { has_land_ = value; }
        }

        private uint guild_point_;
        public uint GuildPoint
        {
            get { return guild_point_; }
            set { guild_point_ = value; }
        }

        private uint guild_rank_;
        public uint GuildRank
        {
            get { return guild_rank_; }
            set { guild_rank_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> wins_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Wins { get { return wins_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> draws_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Draws { get { return draws_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> losses_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Losses { get { return losses_; } }

        public GCGuildInfoPacket Clone() { return new GCGuildInfoPacket(this); }

        public GCGuildInfoPacket(GCGuildInfoPacket other) : this()
        {
            member_count_ = other.member_count_;
            max_member_count_ = other.max_member_count_;
            guild_id_ = other.guild_id_;
            master_pid_ = other.master_pid_;
            exp_ = other.exp_;
            level_ = other.level_;
            name_ = other.name_;
            gold_ = other.gold_;
            has_land_ = other.has_land_;
            guild_point_ = other.guild_point_;
            guild_rank_ = other.guild_rank_;
            wins_.Add(other.wins_);
            draws_.Add(other.draws_);
            losses_.Add(other.losses_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildInfoPacket); }
        
        public bool Equals(GCGuildInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
