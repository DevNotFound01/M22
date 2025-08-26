// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGWeddingReadyPacket : IMessage<DGWeddingReadyPacket>
    {
        private static readonly MessageParser<DGWeddingReadyPacket> _parser = new MessageParser<DGWeddingReadyPacket>(() => new DGWeddingReadyPacket());
        
        public static MessageParser<DGWeddingReadyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGWeddingReadyPacket() { OnConstruction(); }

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

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        public DGWeddingReadyPacket Clone() { return new DGWeddingReadyPacket(this); }

        public DGWeddingReadyPacket(DGWeddingReadyPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
            map_index_ = other.map_index_;
        }

        public override bool Equals(object other) { return Equals(other as DGWeddingReadyPacket); }
        
        public bool Equals(DGWeddingReadyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGWeddingReadyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
