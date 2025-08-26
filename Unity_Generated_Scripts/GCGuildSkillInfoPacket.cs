// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildSkillInfoPacket : IMessage<GCGuildSkillInfoPacket>
    {
        private static readonly MessageParser<GCGuildSkillInfoPacket> _parser = new MessageParser<GCGuildSkillInfoPacket>(() => new GCGuildSkillInfoPacket());
        
        public static MessageParser<GCGuildSkillInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildSkillInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint skill_point_;
        public uint SkillPoint
        {
            get { return skill_point_; }
            set { skill_point_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> skill_levels_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> SkillLevels { get { return skill_levels_; } }

        private uint guild_point_;
        public uint GuildPoint
        {
            get { return guild_point_; }
            set { guild_point_ = value; }
        }

        private uint max_guild_point_;
        public uint MaxGuildPoint
        {
            get { return max_guild_point_; }
            set { max_guild_point_ = value; }
        }

        public GCGuildSkillInfoPacket Clone() { return new GCGuildSkillInfoPacket(this); }

        public GCGuildSkillInfoPacket(GCGuildSkillInfoPacket other) : this()
        {
            skill_point_ = other.skill_point_;
            skill_levels_.Add(other.skill_levels_);
            guild_point_ = other.guild_point_;
            max_guild_point_ = other.max_guild_point_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildSkillInfoPacket); }
        
        public bool Equals(GCGuildSkillInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildSkillInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
