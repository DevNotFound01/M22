// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGWeddingStartPacket : IMessage<DGWeddingStartPacket>
    {
        private static readonly MessageParser<DGWeddingStartPacket> _parser = new MessageParser<DGWeddingStartPacket>(() => new DGWeddingStartPacket());
        
        public static MessageParser<DGWeddingStartPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGWeddingStartPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid1_;
        public uint Pid1
        {
            get { return pid1_; }
            set { pid1_ = value; }
        }

        private uint pid2_;
        public uint Pid2
        {
            get { return pid2_; }
            set { pid2_ = value; }
        }

        public DGWeddingStartPacket Clone() { return new DGWeddingStartPacket(this); }

        public DGWeddingStartPacket(DGWeddingStartPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
        }

        public override bool Equals(object other) { return Equals(other as DGWeddingStartPacket); }
        
        public bool Equals(DGWeddingStartPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGWeddingStartPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
