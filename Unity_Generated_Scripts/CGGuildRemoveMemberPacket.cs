// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildRemoveMemberPacket : IMessage<CGGuildRemoveMemberPacket>
    {
        private static readonly MessageParser<CGGuildRemoveMemberPacket> _parser = new MessageParser<CGGuildRemoveMemberPacket>(() => new CGGuildRemoveMemberPacket());
        
        public static MessageParser<CGGuildRemoveMemberPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildRemoveMemberPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public CGGuildRemoveMemberPacket Clone() { return new CGGuildRemoveMemberPacket(this); }

        public CGGuildRemoveMemberPacket(CGGuildRemoveMemberPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildRemoveMemberPacket); }
        
        public bool Equals(CGGuildRemoveMemberPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildRemoveMemberPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
