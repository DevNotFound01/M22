// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPartyRemovePacket : IMessage<GCPartyRemovePacket>
    {
        private static readonly MessageParser<GCPartyRemovePacket> _parser = new MessageParser<GCPartyRemovePacket>(() => new GCPartyRemovePacket());
        
        public static MessageParser<GCPartyRemovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPartyRemovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GCPartyRemovePacket Clone() { return new GCPartyRemovePacket(this); }

        public GCPartyRemovePacket(GCPartyRemovePacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GCPartyRemovePacket); }
        
        public bool Equals(GCPartyRemovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPartyRemovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
