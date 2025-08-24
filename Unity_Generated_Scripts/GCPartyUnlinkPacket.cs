// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPartyUnlinkPacket : IMessage<GCPartyUnlinkPacket>
    {
        private static readonly MessageParser<GCPartyUnlinkPacket> _parser = new MessageParser<GCPartyUnlinkPacket>(() => new GCPartyUnlinkPacket());
        
        public static MessageParser<GCPartyUnlinkPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPartyUnlinkPacket() { OnConstruction(); }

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

        public GCPartyUnlinkPacket Clone() { return new GCPartyUnlinkPacket(this); }

        public GCPartyUnlinkPacket(GCPartyUnlinkPacket other) : this()
        {
            pid_ = other.pid_;
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCPartyUnlinkPacket); }
        
        public bool Equals(GCPartyUnlinkPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPartyUnlinkPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
