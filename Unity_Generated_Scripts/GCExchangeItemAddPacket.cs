// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCExchangeItemAddPacket : IMessage<GCExchangeItemAddPacket>
    {
        private static readonly MessageParser<GCExchangeItemAddPacket> _parser = new MessageParser<GCExchangeItemAddPacket>(() => new GCExchangeItemAddPacket());
        
        public static MessageParser<GCExchangeItemAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCExchangeItemAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint display_pos_;
        public uint DisplayPos
        {
            get { return display_pos_; }
            set { display_pos_ = value; }
        }

        private TItemData data_;
        public TItemData Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        private bool is_me_;
        public bool IsMe
        {
            get { return is_me_; }
            set { is_me_ = value; }
        }

        public GCExchangeItemAddPacket Clone() { return new GCExchangeItemAddPacket(this); }

        public GCExchangeItemAddPacket(GCExchangeItemAddPacket other) : this()
        {
            display_pos_ = other.display_pos_;
            data_ = other.data_;
            is_me_ = other.is_me_;
        }

        public override bool Equals(object other) { return Equals(other as GCExchangeItemAddPacket); }
        
        public bool Equals(GCExchangeItemAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCExchangeItemAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
