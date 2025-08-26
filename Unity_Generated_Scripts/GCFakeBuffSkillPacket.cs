// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCFakeBuffSkillPacket : IMessage<GCFakeBuffSkillPacket>
    {
        private static readonly MessageParser<GCFakeBuffSkillPacket> _parser = new MessageParser<GCFakeBuffSkillPacket>(() => new GCFakeBuffSkillPacket());
        
        public static MessageParser<GCFakeBuffSkillPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCFakeBuffSkillPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint skill_vnum_;
        public uint SkillVnum
        {
            get { return skill_vnum_; }
            set { skill_vnum_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        public GCFakeBuffSkillPacket Clone() { return new GCFakeBuffSkillPacket(this); }

        public GCFakeBuffSkillPacket(GCFakeBuffSkillPacket other) : this()
        {
            skill_vnum_ = other.skill_vnum_;
            level_ = other.level_;
        }

        public override bool Equals(object other) { return Equals(other as GCFakeBuffSkillPacket); }
        
        public bool Equals(GCFakeBuffSkillPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCFakeBuffSkillPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
