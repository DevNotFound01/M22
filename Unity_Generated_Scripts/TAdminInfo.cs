// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TAdminInfo : IMessage<TAdminInfo>
    {
        private static readonly MessageParser<TAdminInfo> _parser = new MessageParser<TAdminInfo>(() => new TAdminInfo());
        
        public static MessageParser<TAdminInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TAdminInfo() { OnConstruction(); }

        partial void OnConstruction();

        private int id_;
        public int Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private Google.Protobuf.ByteString account_;
        public Google.Protobuf.ByteString Account
        {
            get { return account_; }
            set { account_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private int authority_;
        public int Authority
        {
            get { return authority_; }
            set { authority_ = value; }
        }

        public TAdminInfo Clone() { return new TAdminInfo(this); }

        public TAdminInfo(TAdminInfo other) : this()
        {
            id_ = other.id_;
            account_ = other.account_;
            name_ = other.name_;
            authority_ = other.authority_;
        }

        public override bool Equals(object other) { return Equals(other as TAdminInfo); }
        
        public bool Equals(TAdminInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TAdminInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
