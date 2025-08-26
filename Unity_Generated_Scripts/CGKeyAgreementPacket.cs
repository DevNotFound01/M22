// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGKeyAgreementPacket : IMessage<CGKeyAgreementPacket>
    {
        private static readonly MessageParser<CGKeyAgreementPacket> _parser = new MessageParser<CGKeyAgreementPacket>(() => new CGKeyAgreementPacket());
        
        public static MessageParser<CGKeyAgreementPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGKeyAgreementPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint header_;
        public uint Header
        {
            get { return header_; }
            set { header_ = value; }
        }

        private uint agreed_length_;
        public uint AgreedLength
        {
            get { return agreed_length_; }
            set { agreed_length_ = value; }
        }

        private uint data_length_;
        public uint DataLength
        {
            get { return data_length_; }
            set { data_length_ = value; }
        }

        private Google.Protobuf.ByteString data_;
        public Google.Protobuf.ByteString Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public CGKeyAgreementPacket Clone() { return new CGKeyAgreementPacket(this); }

        public CGKeyAgreementPacket(CGKeyAgreementPacket other) : this()
        {
            header_ = other.header_;
            agreed_length_ = other.agreed_length_;
            data_length_ = other.data_length_;
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as CGKeyAgreementPacket); }
        
        public bool Equals(CGKeyAgreementPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGKeyAgreementPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
