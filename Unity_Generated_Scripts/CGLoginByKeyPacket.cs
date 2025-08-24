// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGLoginByKeyPacket : IMessage<CGLoginByKeyPacket>
    {
        private static readonly MessageParser<CGLoginByKeyPacket> _parser = new MessageParser<CGLoginByKeyPacket>(() => new CGLoginByKeyPacket());
        
        public static MessageParser<CGLoginByKeyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGLoginByKeyPacket() { OnConstruction(); }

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

        private uint locale_;
        public uint Locale
        {
            get { return locale_; }
            set { locale_ = value; }
        }

        public CGLoginByKeyPacket Clone() { return new CGLoginByKeyPacket(this); }

        public CGLoginByKeyPacket(CGLoginByKeyPacket other) : this()
        {
            login_ = other.login_;
            login_key_ = other.login_key_;
            client_key_.Add(other.client_key_);
            locale_ = other.locale_;
        }

        public override bool Equals(object other) { return Equals(other as CGLoginByKeyPacket); }
        
        public bool Equals(CGLoginByKeyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGLoginByKeyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
