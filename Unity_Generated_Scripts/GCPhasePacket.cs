// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPhasePacket : IMessage<GCPhasePacket>
    {
        private static readonly MessageParser<GCPhasePacket> _parser = new MessageParser<GCPhasePacket>(() => new GCPhasePacket());
        
        public static MessageParser<GCPhasePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPhasePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint phase_;
        public uint Phase
        {
            get { return phase_; }
            set { phase_ = value; }
        }

        public GCPhasePacket Clone() { return new GCPhasePacket(this); }

        public GCPhasePacket(GCPhasePacket other) : this()
        {
            phase_ = other.phase_;
        }

        public override bool Equals(object other) { return Equals(other as GCPhasePacket); }
        
        public bool Equals(GCPhasePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPhasePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
