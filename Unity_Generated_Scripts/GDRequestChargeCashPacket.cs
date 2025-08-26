// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDRequestChargeCashPacket : IMessage<GDRequestChargeCashPacket>
    {
        private static readonly MessageParser<GDRequestChargeCashPacket> _parser = new MessageParser<GDRequestChargeCashPacket>(() => new GDRequestChargeCashPacket());
        
        public static MessageParser<GDRequestChargeCashPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDRequestChargeCashPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        private uint amount_;
        public uint Amount
        {
            get { return amount_; }
            set { amount_ = value; }
        }

        private uint charge_type_;
        public uint ChargeType
        {
            get { return charge_type_; }
            set { charge_type_ = value; }
        }

        public GDRequestChargeCashPacket Clone() { return new GDRequestChargeCashPacket(this); }

        public GDRequestChargeCashPacket(GDRequestChargeCashPacket other) : this()
        {
            account_id_ = other.account_id_;
            amount_ = other.amount_;
            charge_type_ = other.charge_type_;
        }

        public override bool Equals(object other) { return Equals(other as GDRequestChargeCashPacket); }
        
        public bool Equals(GDRequestChargeCashPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDRequestChargeCashPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
