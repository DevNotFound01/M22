// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPartyInviteAnswerPacket : IMessage<CGPartyInviteAnswerPacket>
    {
        private static readonly MessageParser<CGPartyInviteAnswerPacket> _parser = new MessageParser<CGPartyInviteAnswerPacket>(() => new CGPartyInviteAnswerPacket());
        
        public static MessageParser<CGPartyInviteAnswerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPartyInviteAnswerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint leader_vid_;
        public uint LeaderVid
        {
            get { return leader_vid_; }
            set { leader_vid_ = value; }
        }

        private bool accept_;
        public bool Accept
        {
            get { return accept_; }
            set { accept_ = value; }
        }

        public CGPartyInviteAnswerPacket Clone() { return new CGPartyInviteAnswerPacket(this); }

        public CGPartyInviteAnswerPacket(CGPartyInviteAnswerPacket other) : this()
        {
            leader_vid_ = other.leader_vid_;
            accept_ = other.accept_;
        }

        public override bool Equals(object other) { return Equals(other as CGPartyInviteAnswerPacket); }
        
        public bool Equals(CGPartyInviteAnswerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPartyInviteAnswerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
