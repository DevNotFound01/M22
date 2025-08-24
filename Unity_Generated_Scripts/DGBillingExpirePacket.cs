// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGBillingExpirePacket : IMessage<DGBillingExpirePacket>
    {
        private static readonly MessageParser<DGBillingExpirePacket> _parser = new MessageParser<DGBillingExpirePacket>(() => new DGBillingExpirePacket());
        
        public static MessageParser<DGBillingExpirePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGBillingExpirePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private uint bill_type_;
        public uint BillType
        {
            get { return bill_type_; }
            set { bill_type_ = value; }
        }

        private uint remain_seconds_;
        public uint RemainSeconds
        {
            get { return remain_seconds_; }
            set { remain_seconds_ = value; }
        }

        public DGBillingExpirePacket Clone() { return new DGBillingExpirePacket(this); }

        public DGBillingExpirePacket(DGBillingExpirePacket other) : this()
        {
            login_ = other.login_;
            bill_type_ = other.bill_type_;
            remain_seconds_ = other.remain_seconds_;
        }

        public override bool Equals(object other) { return Equals(other as DGBillingExpirePacket); }
        
        public bool Equals(DGBillingExpirePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGBillingExpirePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
