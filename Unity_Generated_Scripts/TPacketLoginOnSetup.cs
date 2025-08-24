// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TPacketLoginOnSetup : IMessage<TPacketLoginOnSetup>
    {
        private static readonly MessageParser<TPacketLoginOnSetup> _parser = new MessageParser<TPacketLoginOnSetup>(() => new TPacketLoginOnSetup());
        
        public static MessageParser<TPacketLoginOnSetup> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPacketLoginOnSetup() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private Google.Protobuf.ByteString social_id_;
        public Google.Protobuf.ByteString SocialId
        {
            get { return social_id_; }
            set { social_id_ = value; }
        }

        private Google.Protobuf.ByteString host_;
        public Google.Protobuf.ByteString Host
        {
            get { return host_; }
            set { host_ = value; }
        }

        private uint login_key_;
        public uint LoginKey
        {
            get { return login_key_; }
            set { login_key_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> client_keys_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> ClientKeys { get { return client_keys_; } }

        public TPacketLoginOnSetup Clone() { return new TPacketLoginOnSetup(this); }

        public TPacketLoginOnSetup(TPacketLoginOnSetup other) : this()
        {
            id_ = other.id_;
            login_ = other.login_;
            social_id_ = other.social_id_;
            host_ = other.host_;
            login_key_ = other.login_key_;
            client_keys_.Add(other.client_keys_);
        }

        public override bool Equals(object other) { return Equals(other as TPacketLoginOnSetup); }
        
        public bool Equals(TPacketLoginOnSetup other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPacketLoginOnSetup other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
