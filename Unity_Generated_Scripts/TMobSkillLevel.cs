// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TMobSkillLevel : IMessage<TMobSkillLevel>
    {
        private static readonly MessageParser<TMobSkillLevel> _parser = new MessageParser<TMobSkillLevel>(() => new TMobSkillLevel());
        
        public static MessageParser<TMobSkillLevel> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TMobSkillLevel() { OnConstruction(); }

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

        public TMobSkillLevel Clone() { return new TMobSkillLevel(this); }

        public TMobSkillLevel(TMobSkillLevel other) : this()
        {
            vnum_ = other.vnum_;
            level_ = other.level_;
        }

        public override bool Equals(object other) { return Equals(other as TMobSkillLevel); }
        
        public bool Equals(TMobSkillLevel other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TMobSkillLevel other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
