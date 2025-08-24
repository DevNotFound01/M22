// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDBootPacket : IMessage<GDBootPacket>
    {
        private static readonly MessageParser<GDBootPacket> _parser = new MessageParser<GDBootPacket>(() => new GDBootPacket());
        
        public static MessageParser<GDBootPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDBootPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_range_start_;
        public uint ItemRangeStart
        {
            get { return item_range_start_; }
            set { item_range_start_ = value; }
        }

        private uint item_range_end_;
        public uint ItemRangeEnd
        {
            get { return item_range_end_; }
            set { item_range_end_ = value; }
        }

        private Google.Protobuf.ByteString ip_;
        public Google.Protobuf.ByteString Ip
        {
            get { return ip_; }
            set { ip_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        public GDBootPacket Clone() { return new GDBootPacket(this); }

        public GDBootPacket(GDBootPacket other) : this()
        {
            item_range_start_ = other.item_range_start_;
            item_range_end_ = other.item_range_end_;
            ip_ = other.ip_;
            channel_ = other.channel_;
        }

        public override bool Equals(object other) { return Equals(other as GDBootPacket); }
        
        public bool Equals(GDBootPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDBootPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
