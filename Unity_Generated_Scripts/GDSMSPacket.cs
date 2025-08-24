// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSMSPacket : IMessage<GDSMSPacket>
    {
        private static readonly MessageParser<GDSMSPacket> _parser = new MessageParser<GDSMSPacket>(() => new GDSMSPacket());
        
        public static MessageParser<GDSMSPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSMSPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString from_;
        public Google.Protobuf.ByteString From
        {
            get { return from_; }
            set { from_ = value; }
        }

        private Google.Protobuf.ByteString to_;
        public Google.Protobuf.ByteString To
        {
            get { return to_; }
            set { to_ = value; }
        }

        private Google.Protobuf.ByteString mobile_;
        public Google.Protobuf.ByteString Mobile
        {
            get { return mobile_; }
            set { mobile_ = value; }
        }

        private Google.Protobuf.ByteString msg_;
        public Google.Protobuf.ByteString Msg
        {
            get { return msg_; }
            set { msg_ = value; }
        }

        public GDSMSPacket Clone() { return new GDSMSPacket(this); }

        public GDSMSPacket(GDSMSPacket other) : this()
        {
            from_ = other.from_;
            to_ = other.to_;
            mobile_ = other.mobile_;
            msg_ = other.msg_;
        }

        public override bool Equals(object other) { return Equals(other as GDSMSPacket); }
        
        public bool Equals(GDSMSPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSMSPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
