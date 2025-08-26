// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCHybridCryptSDBPacket : IMessage<GCHybridCryptSDBPacket>
    {
        private static readonly MessageParser<GCHybridCryptSDBPacket> _parser = new MessageParser<GCHybridCryptSDBPacket>(() => new GCHybridCryptSDBPacket());
        
        public static MessageParser<GCHybridCryptSDBPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCHybridCryptSDBPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString data_stream_;
        public Google.Protobuf.ByteString DataStream
        {
            get { return data_stream_; }
            set { data_stream_ = value; }
        }

        public GCHybridCryptSDBPacket Clone() { return new GCHybridCryptSDBPacket(this); }

        public GCHybridCryptSDBPacket(GCHybridCryptSDBPacket other) : this()
        {
            data_stream_ = other.data_stream_;
        }

        public override bool Equals(object other) { return Equals(other as GCHybridCryptSDBPacket); }
        
        public bool Equals(GCHybridCryptSDBPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCHybridCryptSDBPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
