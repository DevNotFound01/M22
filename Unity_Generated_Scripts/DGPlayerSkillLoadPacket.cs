// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPlayerSkillLoadPacket : IMessage<DGPlayerSkillLoadPacket>
    {
        private static readonly MessageParser<DGPlayerSkillLoadPacket> _parser = new MessageParser<DGPlayerSkillLoadPacket>(() => new DGPlayerSkillLoadPacket());
        
        public static MessageParser<DGPlayerSkillLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPlayerSkillLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TPlayerSkill> skills_ = new Google.Protobuf.Collections.RepeatedField<TPlayerSkill>();
        public Google.Protobuf.Collections.RepeatedField<TPlayerSkill> Skills { get { return skills_; } }

        public DGPlayerSkillLoadPacket Clone() { return new DGPlayerSkillLoadPacket(this); }

        public DGPlayerSkillLoadPacket(DGPlayerSkillLoadPacket other) : this()
        {
            pid_ = other.pid_;
            skills_.Add(other.skills_);
        }

        public override bool Equals(object other) { return Equals(other as DGPlayerSkillLoadPacket); }
        
        public bool Equals(DGPlayerSkillLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPlayerSkillLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
