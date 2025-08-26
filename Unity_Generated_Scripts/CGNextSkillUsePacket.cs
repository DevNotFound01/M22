// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGNextSkillUsePacket : IMessage<CGNextSkillUsePacket>
    {
        private static readonly MessageParser<CGNextSkillUsePacket> _parser = new MessageParser<CGNextSkillUsePacket>(() => new CGNextSkillUsePacket());
        
        public static MessageParser<CGNextSkillUsePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGNextSkillUsePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint skill_vnum_;
        public uint SkillVnum
        {
            get { return skill_vnum_; }
            set { skill_vnum_ = value; }
        }

        public CGNextSkillUsePacket Clone() { return new CGNextSkillUsePacket(this); }

        public CGNextSkillUsePacket(CGNextSkillUsePacket other) : this()
        {
            skill_vnum_ = other.skill_vnum_;
        }

        public override bool Equals(object other) { return Equals(other as CGNextSkillUsePacket); }
        
        public bool Equals(CGNextSkillUsePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGNextSkillUsePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
