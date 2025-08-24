// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGTimePacket : IMessage<DGTimePacket>
    {
        private static readonly MessageParser<DGTimePacket> _parser = new MessageParser<DGTimePacket>(() => new DGTimePacket());
        
        public static MessageParser<DGTimePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGTimePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        public DGTimePacket Clone() { return new DGTimePacket(this); }

        public DGTimePacket(DGTimePacket other) : this()
        {
            time_ = other.time_;
        }

        public override bool Equals(object other) { return Equals(other as DGTimePacket); }
        
        public bool Equals(DGTimePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGTimePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
