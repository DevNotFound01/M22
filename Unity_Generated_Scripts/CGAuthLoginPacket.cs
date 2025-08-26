// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuthLoginPacket : IMessage<CGAuthLoginPacket>
    {
        private static readonly MessageParser<CGAuthLoginPacket> _parser = new MessageParser<CGAuthLoginPacket>(() => new CGAuthLoginPacket());
        
        public static MessageParser<CGAuthLoginPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuthLoginPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private Google.Protobuf.ByteString passwd_;
        public Google.Protobuf.ByteString Passwd
        {
            get { return passwd_; }
            set { passwd_ = value; }
        }

        private Google.Protobuf.ByteString hwid_;
        public Google.Protobuf.ByteString Hwid
        {
            get { return hwid_; }
            set { hwid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> client_keys_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> ClientKeys { get { return client_keys_; } }

        private uint version_;
        public uint Version
        {
            get { return version_; }
            set { version_ = value; }
        }

        private uint language_;
        public uint Language
        {
            get { return language_; }
            set { language_ = value; }
        }

        private Google.Protobuf.ByteString pc_name_;
        public Google.Protobuf.ByteString PcName
        {
            get { return pc_name_; }
            set { pc_name_ = value; }
        }

        private Google.Protobuf.ByteString user_name_;
        public Google.Protobuf.ByteString UserName
        {
            get { return user_name_; }
            set { user_name_ = value; }
        }

        private Google.Protobuf.ByteString pc_name_real_;
        public Google.Protobuf.ByteString PcNameReal
        {
            get { return pc_name_real_; }
            set { pc_name_real_ = value; }
        }

        private Google.Protobuf.ByteString user_name_real_;
        public Google.Protobuf.ByteString UserNameReal
        {
            get { return user_name_real_; }
            set { user_name_real_ = value; }
        }

        private Google.Protobuf.ByteString hash_;
        public Google.Protobuf.ByteString Hash
        {
            get { return hash_; }
            set { hash_ = value; }
        }

        public CGAuthLoginPacket Clone() { return new CGAuthLoginPacket(this); }

        public CGAuthLoginPacket(CGAuthLoginPacket other) : this()
        {
            login_ = other.login_;
            passwd_ = other.passwd_;
            hwid_ = other.hwid_;
            client_keys_.Add(other.client_keys_);
            version_ = other.version_;
            language_ = other.language_;
            pc_name_ = other.pc_name_;
            user_name_ = other.user_name_;
            pc_name_real_ = other.pc_name_real_;
            user_name_real_ = other.user_name_real_;
            hash_ = other.hash_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuthLoginPacket); }
        
        public bool Equals(CGAuthLoginPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuthLoginPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
