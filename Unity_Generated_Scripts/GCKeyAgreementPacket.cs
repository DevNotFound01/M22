// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCKeyAgreementPacket : IMessage<GCKeyAgreementPacket>
    {
        private static readonly MessageParser<GCKeyAgreementPacket> _parser = new MessageParser<GCKeyAgreementPacket>(() => new GCKeyAgreementPacket());
        
        public static MessageParser<GCKeyAgreementPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCKeyAgreementPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString data_;
        public Google.Protobuf.ByteString Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        private uint agreed_length_;
        public uint AgreedLength
        {
            get { return agreed_length_; }
            set { agreed_length_ = value; }
        }

        public GCKeyAgreementPacket Clone() { return new GCKeyAgreementPacket(this); }

        public GCKeyAgreementPacket(GCKeyAgreementPacket other) : this()
        {
            data_ = other.data_;
            agreed_length_ = other.agreed_length_;
        }

        public override bool Equals(object other) { return Equals(other as GCKeyAgreementPacket); }
        
        public bool Equals(GCKeyAgreementPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCKeyAgreementPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
