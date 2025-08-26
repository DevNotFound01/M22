// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPartyParameterPacket : IMessage<GCPartyParameterPacket>
    {
        private static readonly MessageParser<GCPartyParameterPacket> _parser = new MessageParser<GCPartyParameterPacket>(() => new GCPartyParameterPacket());
        
        public static MessageParser<GCPartyParameterPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPartyParameterPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint distribute_mode_;
        public uint DistributeMode
        {
            get { return distribute_mode_; }
            set { distribute_mode_ = value; }
        }

        public GCPartyParameterPacket Clone() { return new GCPartyParameterPacket(this); }

        public GCPartyParameterPacket(GCPartyParameterPacket other) : this()
        {
            distribute_mode_ = other.distribute_mode_;
        }

        public override bool Equals(object other) { return Equals(other as GCPartyParameterPacket); }
        
        public bool Equals(GCPartyParameterPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPartyParameterPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
