// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDWeddingReadyPacket : IMessage<GDWeddingReadyPacket>
    {
        private static readonly MessageParser<GDWeddingReadyPacket> _parser = new MessageParser<GDWeddingReadyPacket>(() => new GDWeddingReadyPacket());
        
        public static MessageParser<GDWeddingReadyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDWeddingReadyPacket() { OnConstruction(); }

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

        public GDWeddingReadyPacket Clone() { return new GDWeddingReadyPacket(this); }

        public GDWeddingReadyPacket(GDWeddingReadyPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
            map_index_ = other.map_index_;
        }

        public override bool Equals(object other) { return Equals(other as GDWeddingReadyPacket); }
        
        public bool Equals(GDWeddingReadyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDWeddingReadyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
