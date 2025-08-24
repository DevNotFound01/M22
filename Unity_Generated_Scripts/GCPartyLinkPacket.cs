// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPartyLinkPacket : IMessage<GCPartyLinkPacket>
    {
        private static readonly MessageParser<GCPartyLinkPacket> _parser = new MessageParser<GCPartyLinkPacket>(() => new GCPartyLinkPacket());
        
        public static MessageParser<GCPartyLinkPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPartyLinkPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public GCPartyLinkPacket Clone() { return new GCPartyLinkPacket(this); }

        public GCPartyLinkPacket(GCPartyLinkPacket other) : this()
        {
            pid_ = other.pid_;
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCPartyLinkPacket); }
        
        public bool Equals(GCPartyLinkPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPartyLinkPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
