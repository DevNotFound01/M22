// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPartyInvitePacket : IMessage<GCPartyInvitePacket>
    {
        private static readonly MessageParser<GCPartyInvitePacket> _parser = new MessageParser<GCPartyInvitePacket>(() => new GCPartyInvitePacket());
        
        public static MessageParser<GCPartyInvitePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPartyInvitePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint leader_vid_;
        public uint LeaderVid
        {
            get { return leader_vid_; }
            set { leader_vid_ = value; }
        }

        public GCPartyInvitePacket Clone() { return new GCPartyInvitePacket(this); }

        public GCPartyInvitePacket(GCPartyInvitePacket other) : this()
        {
            leader_vid_ = other.leader_vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCPartyInvitePacket); }
        
        public bool Equals(GCPartyInvitePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPartyInvitePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
