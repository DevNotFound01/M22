// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPetResetSkillPacket : IMessage<CGPetResetSkillPacket>
    {
        private static readonly MessageParser<CGPetResetSkillPacket> _parser = new MessageParser<CGPetResetSkillPacket>(() => new CGPetResetSkillPacket());
        
        public static MessageParser<CGPetResetSkillPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPetResetSkillPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos reset_cell_;
        public TItemPos ResetCell
        {
            get { return reset_cell_; }
            set { reset_cell_ = value; }
        }

        private uint skill_index_;
        public uint SkillIndex
        {
            get { return skill_index_; }
            set { skill_index_ = value; }
        }

        public CGPetResetSkillPacket Clone() { return new CGPetResetSkillPacket(this); }

        public CGPetResetSkillPacket(CGPetResetSkillPacket other) : this()
        {
            reset_cell_ = other.reset_cell_;
            skill_index_ = other.skill_index_;
        }

        public override bool Equals(object other) { return Equals(other as CGPetResetSkillPacket); }
        
        public bool Equals(CGPetResetSkillPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPetResetSkillPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
