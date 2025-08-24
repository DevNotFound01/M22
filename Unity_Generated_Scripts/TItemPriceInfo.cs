// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemPriceInfo : IMessage<TItemPriceInfo>
    {
        private static readonly MessageParser<TItemPriceInfo> _parser = new MessageParser<TItemPriceInfo>(() => new TItemPriceInfo());
        
        public static MessageParser<TItemPriceInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemPriceInfo() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private long price_;
        public long Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        public TItemPriceInfo Clone() { return new TItemPriceInfo(this); }

        public TItemPriceInfo(TItemPriceInfo other) : this()
        {
            vnum_ = other.vnum_;
            price_ = other.price_;
        }

        public override bool Equals(object other) { return Equals(other as TItemPriceInfo); }
        
        public bool Equals(TItemPriceInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemPriceInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
