// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TDataAuctionSearch : IMessage<TDataAuctionSearch>
    {
        private static readonly MessageParser<TDataAuctionSearch> _parser = new MessageParser<TDataAuctionSearch>(() => new TDataAuctionSearch());
        
        public static MessageParser<TDataAuctionSearch> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TDataAuctionSearch() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> sub_types_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> SubTypes { get { return sub_types_; } }

        private Google.Protobuf.ByteString search_text_;
        public Google.Protobuf.ByteString SearchText
        {
            get { return search_text_; }
            set { search_text_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<ItemType> types_ = new Google.Protobuf.Collections.RepeatedField<ItemType>();
        public Google.Protobuf.Collections.RepeatedField<ItemType> Types { get { return types_; } }

        private int socket0_;
        public int Socket0
        {
            get { return socket0_; }
            set { socket0_ = value; }
        }

        private int value0_;
        public int Value0
        {
            get { return value0_; }
            set { value0_ = value; }
        }

        private uint include_anti_flag_;
        public uint IncludeAntiFlag
        {
            get { return include_anti_flag_; }
            set { include_anti_flag_ = value; }
        }

        public TDataAuctionSearch Clone() { return new TDataAuctionSearch(this); }

        public TDataAuctionSearch(TDataAuctionSearch other) : this()
        {
            type_ = other.type_;
            sub_types_.Add(other.sub_types_);
            search_text_ = other.search_text_;
            types_.Add(other.types_);
            socket0_ = other.socket0_;
            value0_ = other.value0_;
            include_anti_flag_ = other.include_anti_flag_;
        }

        public override bool Equals(object other) { return Equals(other as TDataAuctionSearch); }
        
        public bool Equals(TDataAuctionSearch other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TDataAuctionSearch other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
