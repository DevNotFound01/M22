// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDCombatZoneSkillsCachePacket : IMessage<GDCombatZoneSkillsCachePacket>
    {
        private static readonly MessageParser<GDCombatZoneSkillsCachePacket> _parser = new MessageParser<GDCombatZoneSkillsCachePacket>(() => new GDCombatZoneSkillsCachePacket());
        
        public static MessageParser<GDCombatZoneSkillsCachePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDCombatZoneSkillsCachePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint skill_level1_;
        public uint SkillLevel1
        {
            get { return skill_level1_; }
            set { skill_level1_ = value; }
        }

        private uint skill_level2_;
        public uint SkillLevel2
        {
            get { return skill_level2_; }
            set { skill_level2_ = value; }
        }

        private uint skill_level3_;
        public uint SkillLevel3
        {
            get { return skill_level3_; }
            set { skill_level3_ = value; }
        }

        private uint skill_level4_;
        public uint SkillLevel4
        {
            get { return skill_level4_; }
            set { skill_level4_ = value; }
        }

        private uint skill_level5_;
        public uint SkillLevel5
        {
            get { return skill_level5_; }
            set { skill_level5_ = value; }
        }

        private uint skill_level6_;
        public uint SkillLevel6
        {
            get { return skill_level6_; }
            set { skill_level6_ = value; }
        }

        public GDCombatZoneSkillsCachePacket Clone() { return new GDCombatZoneSkillsCachePacket(this); }

        public GDCombatZoneSkillsCachePacket(GDCombatZoneSkillsCachePacket other) : this()
        {
            pid_ = other.pid_;
            skill_level1_ = other.skill_level1_;
            skill_level2_ = other.skill_level2_;
            skill_level3_ = other.skill_level3_;
            skill_level4_ = other.skill_level4_;
            skill_level5_ = other.skill_level5_;
            skill_level6_ = other.skill_level6_;
        }

        public override bool Equals(object other) { return Equals(other as GDCombatZoneSkillsCachePacket); }
        
        public bool Equals(GDCombatZoneSkillsCachePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDCombatZoneSkillsCachePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
