// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPartyInvitePacket : IMessage<CGPartyInvitePacket>
    {
        private static readonly MessageParser<CGPartyInvitePacket> _parser = new MessageParser<CGPartyInvitePacket>(() => new CGPartyInvitePacket());
        
        public static MessageParser<CGPartyInvitePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPartyInvitePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public CGPartyInvitePacket Clone() { return new CGPartyInvitePacket(this); }

        public CGPartyInvitePacket(CGPartyInvitePacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as CGPartyInvitePacket); }
        
        public bool Equals(CGPartyInvitePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPartyInvitePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
