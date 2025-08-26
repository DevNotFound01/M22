// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGSpareItemIDRangePacket : IMessage<DGSpareItemIDRangePacket>
    {
        private static readonly MessageParser<DGSpareItemIDRangePacket> _parser = new MessageParser<DGSpareItemIDRangePacket>(() => new DGSpareItemIDRangePacket());
        
        public static MessageParser<DGSpareItemIDRangePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGSpareItemIDRangePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemIDRangeTable data_;
        public TItemIDRangeTable Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public DGSpareItemIDRangePacket Clone() { return new DGSpareItemIDRangePacket(this); }

        public DGSpareItemIDRangePacket(DGSpareItemIDRangePacket other) : this()
        {
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as DGSpareItemIDRangePacket); }
        
        public bool Equals(DGSpareItemIDRangePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGSpareItemIDRangePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
