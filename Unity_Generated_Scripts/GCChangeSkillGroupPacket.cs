// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCChangeSkillGroupPacket : IMessage<GCChangeSkillGroupPacket>
    {
        private static readonly MessageParser<GCChangeSkillGroupPacket> _parser = new MessageParser<GCChangeSkillGroupPacket>(() => new GCChangeSkillGroupPacket());
        
        public static MessageParser<GCChangeSkillGroupPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCChangeSkillGroupPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint skill_group_;
        public uint SkillGroup
        {
            get { return skill_group_; }
            set { skill_group_ = value; }
        }

        public GCChangeSkillGroupPacket Clone() { return new GCChangeSkillGroupPacket(this); }

        public GCChangeSkillGroupPacket(GCChangeSkillGroupPacket other) : this()
        {
            skill_group_ = other.skill_group_;
        }

        public override bool Equals(object other) { return Equals(other as GCChangeSkillGroupPacket); }
        
        public bool Equals(GCChangeSkillGroupPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCChangeSkillGroupPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
