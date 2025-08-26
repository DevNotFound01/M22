// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSafeboxChangePasswordPacket : IMessage<GDSafeboxChangePasswordPacket>
    {
        private static readonly MessageParser<GDSafeboxChangePasswordPacket> _parser = new MessageParser<GDSafeboxChangePasswordPacket>(() => new GDSafeboxChangePasswordPacket());
        
        public static MessageParser<GDSafeboxChangePasswordPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSafeboxChangePasswordPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        private Google.Protobuf.ByteString old_password_;
        public Google.Protobuf.ByteString OldPassword
        {
            get { return old_password_; }
            set { old_password_ = value; }
        }

        private Google.Protobuf.ByteString new_password_;
        public Google.Protobuf.ByteString NewPassword
        {
            get { return new_password_; }
            set { new_password_ = value; }
        }

        public GDSafeboxChangePasswordPacket Clone() { return new GDSafeboxChangePasswordPacket(this); }

        public GDSafeboxChangePasswordPacket(GDSafeboxChangePasswordPacket other) : this()
        {
            account_id_ = other.account_id_;
            old_password_ = other.old_password_;
            new_password_ = other.new_password_;
        }

        public override bool Equals(object other) { return Equals(other as GDSafeboxChangePasswordPacket); }
        
        public bool Equals(GDSafeboxChangePasswordPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSafeboxChangePasswordPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
