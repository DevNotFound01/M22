// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPartyPositionPacket : IMessage<GCPartyPositionPacket>
    {
        private static readonly MessageParser<GCPartyPositionPacket> _parser = new MessageParser<GCPartyPositionPacket>(() => new GCPartyPositionPacket());
        
        public static MessageParser<GCPartyPositionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPartyPositionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint x_;
        public uint X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private uint y_;
        public uint Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        public GCPartyPositionPacket Clone() { return new GCPartyPositionPacket(this); }

        public GCPartyPositionPacket(GCPartyPositionPacket other) : this()
        {
            pid_ = other.pid_;
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as GCPartyPositionPacket); }
        
        public bool Equals(GCPartyPositionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPartyPositionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
