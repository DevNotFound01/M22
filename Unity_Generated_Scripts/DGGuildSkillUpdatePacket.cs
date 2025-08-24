// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildSkillUpdatePacket : IMessage<DGGuildSkillUpdatePacket>
    {
        private static readonly MessageParser<DGGuildSkillUpdatePacket> _parser = new MessageParser<DGGuildSkillUpdatePacket>(() => new DGGuildSkillUpdatePacket());
        
        public static MessageParser<DGGuildSkillUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildSkillUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int amount_;
        public int Amount
        {
            get { return amount_; }
            set { amount_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> skill_levels_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> SkillLevels { get { return skill_levels_; } }

        private uint skill_point_;
        public uint SkillPoint
        {
            get { return skill_point_; }
            set { skill_point_ = value; }
        }

        private uint save_;
        public uint Save
        {
            get { return save_; }
            set { save_ = value; }
        }

        public DGGuildSkillUpdatePacket Clone() { return new DGGuildSkillUpdatePacket(this); }

        public DGGuildSkillUpdatePacket(DGGuildSkillUpdatePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            amount_ = other.amount_;
            skill_levels_.Add(other.skill_levels_);
            skill_point_ = other.skill_point_;
            save_ = other.save_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildSkillUpdatePacket); }
        
        public bool Equals(DGGuildSkillUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildSkillUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
