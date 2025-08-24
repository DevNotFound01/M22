// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildAddMemberPacket : IMessage<CGGuildAddMemberPacket>
    {
        private static readonly MessageParser<CGGuildAddMemberPacket> _parser = new MessageParser<CGGuildAddMemberPacket>(() => new CGGuildAddMemberPacket());
        
        public static MessageParser<CGGuildAddMemberPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildAddMemberPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public CGGuildAddMemberPacket Clone() { return new CGGuildAddMemberPacket(this); }

        public CGGuildAddMemberPacket(CGGuildAddMemberPacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildAddMemberPacket); }
        
        public bool Equals(CGGuildAddMemberPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildAddMemberPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
