// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TGayaShopData : IMessage<TGayaShopData>
    {
        private static readonly MessageParser<TGayaShopData> _parser = new MessageParser<TGayaShopData>(() => new TGayaShopData());
        
        public static MessageParser<TGayaShopData> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TGayaShopData() { OnConstruction(); }

        partial void OnConstruction();

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        private uint price_;
        public uint Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        public TGayaShopData Clone() { return new TGayaShopData(this); }

        public TGayaShopData(TGayaShopData other) : this()
        {
            pos_ = other.pos_;
            vnum_ = other.vnum_;
            count_ = other.count_;
            price_ = other.price_;
        }

        public override bool Equals(object other) { return Equals(other as TGayaShopData); }
        
        public bool Equals(TGayaShopData other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TGayaShopData other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
