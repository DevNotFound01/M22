// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPointChangePacket : IMessage<GCPointChangePacket>
    {
        private static readonly MessageParser<GCPointChangePacket> _parser = new MessageParser<GCPointChangePacket>(() => new GCPointChangePacket());
        
        public static MessageParser<GCPointChangePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPointChangePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private long amount_;
        public long Amount
        {
            get { return amount_; }
            set { amount_ = value; }
        }

        private long value_;
        public long Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        public GCPointChangePacket Clone() { return new GCPointChangePacket(this); }

        public GCPointChangePacket(GCPointChangePacket other) : this()
        {
            vid_ = other.vid_;
            type_ = other.type_;
            amount_ = other.amount_;
            value_ = other.value_;
        }

        public override bool Equals(object other) { return Equals(other as GCPointChangePacket); }
        
        public bool Equals(GCPointChangePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPointChangePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
