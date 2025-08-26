// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildSkillUsableChangePacket : IMessage<DGGuildSkillUsableChangePacket>
    {
        private static readonly MessageParser<DGGuildSkillUsableChangePacket> _parser = new MessageParser<DGGuildSkillUsableChangePacket>(() => new DGGuildSkillUsableChangePacket());
        
        public static MessageParser<DGGuildSkillUsableChangePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildSkillUsableChangePacket() { OnConstruction(); }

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

        private bool usable_;
        public bool Usable
        {
            get { return usable_; }
            set { usable_ = value; }
        }

        public DGGuildSkillUsableChangePacket Clone() { return new DGGuildSkillUsableChangePacket(this); }

        public DGGuildSkillUsableChangePacket(DGGuildSkillUsableChangePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            skill_vnum_ = other.skill_vnum_;
            usable_ = other.usable_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildSkillUsableChangePacket); }
        
        public bool Equals(DGGuildSkillUsableChangePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildSkillUsableChangePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
