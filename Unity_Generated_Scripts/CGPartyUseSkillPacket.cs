// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPartyUseSkillPacket : IMessage<CGPartyUseSkillPacket>
    {
        private static readonly MessageParser<CGPartyUseSkillPacket> _parser = new MessageParser<CGPartyUseSkillPacket>(() => new CGPartyUseSkillPacket());
        
        public static MessageParser<CGPartyUseSkillPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPartyUseSkillPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint skill_index_;
        public uint SkillIndex
        {
            get { return skill_index_; }
            set { skill_index_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public CGPartyUseSkillPacket Clone() { return new CGPartyUseSkillPacket(this); }

        public CGPartyUseSkillPacket(CGPartyUseSkillPacket other) : this()
        {
            skill_index_ = other.skill_index_;
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as CGPartyUseSkillPacket); }
        
        public bool Equals(CGPartyUseSkillPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPartyUseSkillPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
