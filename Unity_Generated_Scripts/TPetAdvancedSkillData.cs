// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TPetAdvancedSkillData : IMessage<TPetAdvancedSkillData>
    {
        private static readonly MessageParser<TPetAdvancedSkillData> _parser = new MessageParser<TPetAdvancedSkillData>(() => new TPetAdvancedSkillData());
        
        public static MessageParser<TPetAdvancedSkillData> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPetAdvancedSkillData() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private bool changed_;
        public bool Changed
        {
            get { return changed_; }
            set { changed_ = value; }
        }

        public TPetAdvancedSkillData Clone() { return new TPetAdvancedSkillData(this); }

        public TPetAdvancedSkillData(TPetAdvancedSkillData other) : this()
        {
            vnum_ = other.vnum_;
            level_ = other.level_;
            changed_ = other.changed_;
        }

        public override bool Equals(object other) { return Equals(other as TPetAdvancedSkillData); }
        
        public bool Equals(TPetAdvancedSkillData other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPetAdvancedSkillData other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
