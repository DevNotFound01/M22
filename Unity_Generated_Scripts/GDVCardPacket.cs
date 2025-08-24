// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDVCardPacket : IMessage<GDVCardPacket>
    {
        private static readonly MessageParser<GDVCardPacket> _parser = new MessageParser<GDVCardPacket>(() => new GDVCardPacket());
        
        public static MessageParser<GDVCardPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDVCardPacket() { OnConstruction(); }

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

        public GDVCardPacket Clone() { return new GDVCardPacket(this); }

        public GDVCardPacket(GDVCardPacket other) : this()
        {
            id_ = other.id_;
            sell_character_ = other.sell_character_;
            sell_account_ = other.sell_account_;
            buy_character_ = other.buy_character_;
            buy_account_ = other.buy_account_;
        }

        public override bool Equals(object other) { return Equals(other as GDVCardPacket); }
        
        public bool Equals(GDVCardPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDVCardPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
