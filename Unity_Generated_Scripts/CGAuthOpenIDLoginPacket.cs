// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuthOpenIDLoginPacket : IMessage<CGAuthOpenIDLoginPacket>
    {
        private static readonly MessageParser<CGAuthOpenIDLoginPacket> _parser = new MessageParser<CGAuthOpenIDLoginPacket>(() => new CGAuthOpenIDLoginPacket());
        
        public static MessageParser<CGAuthOpenIDLoginPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuthOpenIDLoginPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString auth_key_;
        public Google.Protobuf.ByteString AuthKey
        {
            get { return auth_key_; }
            set { auth_key_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> client_keys_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> ClientKeys { get { return client_keys_; } }

        public CGAuthOpenIDLoginPacket Clone() { return new CGAuthOpenIDLoginPacket(this); }

        public CGAuthOpenIDLoginPacket(CGAuthOpenIDLoginPacket other) : this()
        {
            auth_key_ = other.auth_key_;
            client_keys_.Add(other.client_keys_);
        }

        public override bool Equals(object other) { return Equals(other as CGAuthOpenIDLoginPacket); }
        
        public bool Equals(CGAuthOpenIDLoginPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuthOpenIDLoginPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
