// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCHybridCryptKeysPacket : IMessage<GCHybridCryptKeysPacket>
    {
        private static readonly MessageParser<GCHybridCryptKeysPacket> _parser = new MessageParser<GCHybridCryptKeysPacket>(() => new GCHybridCryptKeysPacket());
        
        public static MessageParser<GCHybridCryptKeysPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCHybridCryptKeysPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString data_stream_;
        public Google.Protobuf.ByteString DataStream
        {
            get { return data_stream_; }
            set { data_stream_ = value; }
        }

        public GCHybridCryptKeysPacket Clone() { return new GCHybridCryptKeysPacket(this); }

        public GCHybridCryptKeysPacket(GCHybridCryptKeysPacket other) : this()
        {
            data_stream_ = other.data_stream_;
        }

        public override bool Equals(object other) { return Equals(other as GCHybridCryptKeysPacket); }
        
        public bool Equals(GCHybridCryptKeysPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCHybridCryptKeysPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
