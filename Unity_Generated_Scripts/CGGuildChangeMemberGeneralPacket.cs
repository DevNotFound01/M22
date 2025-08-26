// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildChangeMemberGeneralPacket : IMessage<CGGuildChangeMemberGeneralPacket>
    {
        private static readonly MessageParser<CGGuildChangeMemberGeneralPacket> _parser = new MessageParser<CGGuildChangeMemberGeneralPacket>(() => new CGGuildChangeMemberGeneralPacket());
        
        public static MessageParser<CGGuildChangeMemberGeneralPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildChangeMemberGeneralPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private bool is_general_;
        public bool IsGeneral
        {
            get { return is_general_; }
            set { is_general_ = value; }
        }

        public CGGuildChangeMemberGeneralPacket Clone() { return new CGGuildChangeMemberGeneralPacket(this); }

        public CGGuildChangeMemberGeneralPacket(CGGuildChangeMemberGeneralPacket other) : this()
        {
            pid_ = other.pid_;
            is_general_ = other.is_general_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildChangeMemberGeneralPacket); }
        
        public bool Equals(CGGuildChangeMemberGeneralPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildChangeMemberGeneralPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
