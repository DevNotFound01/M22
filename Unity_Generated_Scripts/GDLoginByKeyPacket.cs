// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDLoginByKeyPacket : IMessage<GDLoginByKeyPacket>
    {
        private static readonly MessageParser<GDLoginByKeyPacket> _parser = new MessageParser<GDLoginByKeyPacket>(() => new GDLoginByKeyPacket());
        
        public static MessageParser<GDLoginByKeyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDLoginByKeyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private uint login_key_;
        public uint LoginKey
        {
            get { return login_key_; }
            set { login_key_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> client_key_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> ClientKey { get { return client_key_; } }

        private Google.Protobuf.ByteString ip_;
        public Google.Protobuf.ByteString Ip
        {
            get { return ip_; }
            set { ip_ = value; }
        }

        public GDLoginByKeyPacket Clone() { return new GDLoginByKeyPacket(this); }

        public GDLoginByKeyPacket(GDLoginByKeyPacket other) : this()
        {
            login_ = other.login_;
            login_key_ = other.login_key_;
            client_key_.Add(other.client_key_);
            ip_ = other.ip_;
        }

        public override bool Equals(object other) { return Equals(other as GDLoginByKeyPacket); }
        
        public bool Equals(GDLoginByKeyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDLoginByKeyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
