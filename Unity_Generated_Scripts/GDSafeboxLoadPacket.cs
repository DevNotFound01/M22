// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSafeboxLoadPacket : IMessage<GDSafeboxLoadPacket>
    {
        private static readonly MessageParser<GDSafeboxLoadPacket> _parser = new MessageParser<GDSafeboxLoadPacket>(() => new GDSafeboxLoadPacket());
        
        public static MessageParser<GDSafeboxLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSafeboxLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private Google.Protobuf.ByteString password_;
        public Google.Protobuf.ByteString Password
        {
            get { return password_; }
            set { password_ = value; }
        }

        private bool is_mall_;
        public bool IsMall
        {
            get { return is_mall_; }
            set { is_mall_ = value; }
        }

        public GDSafeboxLoadPacket Clone() { return new GDSafeboxLoadPacket(this); }

        public GDSafeboxLoadPacket(GDSafeboxLoadPacket other) : this()
        {
            account_id_ = other.account_id_;
            login_ = other.login_;
            password_ = other.password_;
            is_mall_ = other.is_mall_;
        }

        public override bool Equals(object other) { return Equals(other as GDSafeboxLoadPacket); }
        
        public bool Equals(GDSafeboxLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSafeboxLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
