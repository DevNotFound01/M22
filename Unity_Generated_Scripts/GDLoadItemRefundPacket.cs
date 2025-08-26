// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDLoadItemRefundPacket : IMessage<GDLoadItemRefundPacket>
    {
        private static readonly MessageParser<GDLoadItemRefundPacket> _parser = new MessageParser<GDLoadItemRefundPacket>(() => new GDLoadItemRefundPacket());
        
        public static MessageParser<GDLoadItemRefundPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDLoadItemRefundPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GDLoadItemRefundPacket Clone() { return new GDLoadItemRefundPacket(this); }

        public GDLoadItemRefundPacket(GDLoadItemRefundPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GDLoadItemRefundPacket); }
        
        public bool Equals(GDLoadItemRefundPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDLoadItemRefundPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
