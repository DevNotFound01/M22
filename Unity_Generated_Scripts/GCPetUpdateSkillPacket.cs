// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetUpdateSkillPacket : IMessage<GCPetUpdateSkillPacket>
    {
        private static readonly MessageParser<GCPetUpdateSkillPacket> _parser = new MessageParser<GCPetUpdateSkillPacket>(() => new GCPetUpdateSkillPacket());
        
        public static MessageParser<GCPetUpdateSkillPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetUpdateSkillPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private TPetAdvancedSkillData skill_;
        public TPetAdvancedSkillData Skill
        {
            get { return skill_; }
            set { skill_ = value; }
        }

        public GCPetUpdateSkillPacket Clone() { return new GCPetUpdateSkillPacket(this); }

        public GCPetUpdateSkillPacket(GCPetUpdateSkillPacket other) : this()
        {
            index_ = other.index_;
            skill_ = other.skill_;
        }

        public override bool Equals(object other) { return Equals(other as GCPetUpdateSkillPacket); }
        
        public bool Equals(GCPetUpdateSkillPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetUpdateSkillPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
