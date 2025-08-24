// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCHandshakePacket : IMessage<GCHandshakePacket>
    {
        private static readonly MessageParser<GCHandshakePacket> _parser = new MessageParser<GCHandshakePacket>(() => new GCHandshakePacket());
        
        public static MessageParser<GCHandshakePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCHandshakePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint handshake_;
        public uint Handshake
        {
            get { return handshake_; }
            set { handshake_ = value; }
        }

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        private int delta_;
        public int Delta
        {
            get { return delta_; }
            set { delta_ = value; }
        }

        private uint crypt_key_;
        public uint CryptKey
        {
            get { return crypt_key_; }
            set { crypt_key_ = value; }
        }

        public GCHandshakePacket Clone() { return new GCHandshakePacket(this); }

        public GCHandshakePacket(GCHandshakePacket other) : this()
        {
            handshake_ = other.handshake_;
            time_ = other.time_;
            delta_ = other.delta_;
            crypt_key_ = other.crypt_key_;
        }

        public override bool Equals(object other) { return Equals(other as GCHandshakePacket); }
        
        public bool Equals(GCHandshakePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCHandshakePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
