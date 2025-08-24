// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TShopExTabData : IMessage<TShopExTabData>
    {
        private static readonly MessageParser<TShopExTabData> _parser = new MessageParser<TShopExTabData>(() => new TShopExTabData());
        
        public static MessageParser<TShopExTabData> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TShopExTabData() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint coin_type_;
        public uint CoinType
        {
            get { return coin_type_; }
            set { coin_type_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TShopItemTable> items_ = new Google.Protobuf.Collections.RepeatedField<TShopItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopItemTable> Items { get { return items_; } }

        public TShopExTabData Clone() { return new TShopExTabData(this); }

        public TShopExTabData(TShopExTabData other) : this()
        {
            name_ = other.name_;
            coin_type_ = other.coin_type_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as TShopExTabData); }
        
        public bool Equals(TShopExTabData other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TShopExTabData other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
