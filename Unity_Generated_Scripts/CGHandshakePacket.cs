// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGHandshakePacket : IMessage<CGHandshakePacket>
    {
        private static readonly MessageParser<CGHandshakePacket> _parser = new MessageParser<CGHandshakePacket>(() => new CGHandshakePacket());
        
        public static MessageParser<CGHandshakePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGHandshakePacket() { OnConstruction(); }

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

        private Google.Protobuf.ByteString crypt_data_;
        public Google.Protobuf.ByteString CryptData
        {
            get { return crypt_data_; }
            set { crypt_data_ = value; }
        }

        public CGHandshakePacket Clone() { return new CGHandshakePacket(this); }

        public CGHandshakePacket(CGHandshakePacket other) : this()
        {
            handshake_ = other.handshake_;
            time_ = other.time_;
            delta_ = other.delta_;
            crypt_data_ = other.crypt_data_;
        }

        public override bool Equals(object other) { return Equals(other as CGHandshakePacket); }
        
        public bool Equals(CGHandshakePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGHandshakePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
