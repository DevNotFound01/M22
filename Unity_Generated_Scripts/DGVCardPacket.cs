// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGVCardPacket : IMessage<DGVCardPacket>
    {
        private static readonly MessageParser<DGVCardPacket> _parser = new MessageParser<DGVCardPacket>(() => new DGVCardPacket());
        
        public static MessageParser<DGVCardPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGVCardPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private Google.Protobuf.ByteString sell_character_;
        public Google.Protobuf.ByteString SellCharacter
        {
            get { return sell_character_; }
            set { sell_character_ = value; }
        }

        private Google.Protobuf.ByteString sell_account_;
        public Google.Protobuf.ByteString SellAccount
        {
            get { return sell_account_; }
            set { sell_account_ = value; }
        }

        private Google.Protobuf.ByteString buy_character_;
        public Google.Protobuf.ByteString BuyCharacter
        {
            get { return buy_character_; }
            set { buy_character_ = value; }
        }

        private Google.Protobuf.ByteString buy_account_;
        public Google.Protobuf.ByteString BuyAccount
        {
            get { return buy_account_; }
            set { buy_account_ = value; }
        }

        public DGVCardPacket Clone() { return new DGVCardPacket(this); }

        public DGVCardPacket(DGVCardPacket other) : this()
        {
            id_ = other.id_;
            sell_character_ = other.sell_character_;
            sell_account_ = other.sell_account_;
            buy_character_ = other.buy_character_;
            buy_account_ = other.buy_account_;
        }

        public override bool Equals(object other) { return Equals(other as DGVCardPacket); }
        
        public bool Equals(DGVCardPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGVCardPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
