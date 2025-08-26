// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildSkillUpdatePacket : IMessage<GDGuildSkillUpdatePacket>
    {
        private static readonly MessageParser<GDGuildSkillUpdatePacket> _parser = new MessageParser<GDGuildSkillUpdatePacket>(() => new GDGuildSkillUpdatePacket());
        
        public static MessageParser<GDGuildSkillUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildSkillUpdatePacket() { OnConstruction(); }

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

        private bool save_;
        public bool Save
        {
            get { return save_; }
            set { save_ = value; }
        }

        public GDGuildSkillUpdatePacket Clone() { return new GDGuildSkillUpdatePacket(this); }

        public GDGuildSkillUpdatePacket(GDGuildSkillUpdatePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            amount_ = other.amount_;
            skill_levels_.Add(other.skill_levels_);
            skill_point_ = other.skill_point_;
            save_ = other.save_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildSkillUpdatePacket); }
        
        public bool Equals(GDGuildSkillUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildSkillUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
