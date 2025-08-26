// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildUseSkillPacket : IMessage<GDGuildUseSkillPacket>
    {
        private static readonly MessageParser<GDGuildUseSkillPacket> _parser = new MessageParser<GDGuildUseSkillPacket>(() => new GDGuildUseSkillPacket());
        
        public static MessageParser<GDGuildUseSkillPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildUseSkillPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint skill_vnum_;
        public uint SkillVnum
        {
            get { return skill_vnum_; }
            set { skill_vnum_ = value; }
        }

        private uint cooltime_;
        public uint Cooltime
        {
            get { return cooltime_; }
            set { cooltime_ = value; }
        }

        public GDGuildUseSkillPacket Clone() { return new GDGuildUseSkillPacket(this); }

        public GDGuildUseSkillPacket(GDGuildUseSkillPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            skill_vnum_ = other.skill_vnum_;
            cooltime_ = other.cooltime_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildUseSkillPacket); }
        
        public bool Equals(GDGuildUseSkillPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildUseSkillPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
