// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildUseSkillPacket : IMessage<CGGuildUseSkillPacket>
    {
        private static readonly MessageParser<CGGuildUseSkillPacket> _parser = new MessageParser<CGGuildUseSkillPacket>(() => new CGGuildUseSkillPacket());
        
        public static MessageParser<CGGuildUseSkillPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildUseSkillPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public CGGuildUseSkillPacket Clone() { return new CGGuildUseSkillPacket(this); }

        public CGGuildUseSkillPacket(CGGuildUseSkillPacket other) : this()
        {
            vnum_ = other.vnum_;
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildUseSkillPacket); }
        
        public bool Equals(CGGuildUseSkillPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildUseSkillPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
