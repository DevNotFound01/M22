// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGSetSkillColorPacket : IMessage<CGSetSkillColorPacket>
    {
        private static readonly MessageParser<CGSetSkillColorPacket> _parser = new MessageParser<CGSetSkillColorPacket>(() => new CGSetSkillColorPacket());
        
        public static MessageParser<CGSetSkillColorPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGSetSkillColorPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint skill_;
        public uint Skill
        {
            get { return skill_; }
            set { skill_ = value; }
        }

        private uint col1_;
        public uint Col1
        {
            get { return col1_; }
            set { col1_ = value; }
        }

        private uint col2_;
        public uint Col2
        {
            get { return col2_; }
            set { col2_ = value; }
        }

        private uint col3_;
        public uint Col3
        {
            get { return col3_; }
            set { col3_ = value; }
        }

        private uint col4_;
        public uint Col4
        {
            get { return col4_; }
            set { col4_ = value; }
        }

        private uint col5_;
        public uint Col5
        {
            get { return col5_; }
            set { col5_ = value; }
        }

        public CGSetSkillColorPacket Clone() { return new CGSetSkillColorPacket(this); }

        public CGSetSkillColorPacket(CGSetSkillColorPacket other) : this()
        {
            skill_ = other.skill_;
            col1_ = other.col1_;
            col2_ = other.col2_;
            col3_ = other.col3_;
            col4_ = other.col4_;
            col5_ = other.col5_;
        }

        public override bool Equals(object other) { return Equals(other as CGSetSkillColorPacket); }
        
        public bool Equals(CGSetSkillColorPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGSetSkillColorPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
