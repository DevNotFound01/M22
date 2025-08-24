// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuthSuccessOpenIDPacket : IMessage<GCAuthSuccessOpenIDPacket>
    {
        private static readonly MessageParser<GCAuthSuccessOpenIDPacket> _parser = new MessageParser<GCAuthSuccessOpenIDPacket>(() => new GCAuthSuccessOpenIDPacket());
        
        public static MessageParser<GCAuthSuccessOpenIDPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuthSuccessOpenIDPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint login_key_;
        public uint LoginKey
        {
            get { return login_key_; }
            set { login_key_ = value; }
        }

        private bool result_;
        public bool Result
        {
            get { return result_; }
            set { result_ = value; }
        }

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        public GCAuthSuccessOpenIDPacket Clone() { return new GCAuthSuccessOpenIDPacket(this); }

        public GCAuthSuccessOpenIDPacket(GCAuthSuccessOpenIDPacket other) : this()
        {
            login_key_ = other.login_key_;
            result_ = other.result_;
            login_ = other.login_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuthSuccessOpenIDPacket); }
        
        public bool Equals(GCAuthSuccessOpenIDPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuthSuccessOpenIDPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
