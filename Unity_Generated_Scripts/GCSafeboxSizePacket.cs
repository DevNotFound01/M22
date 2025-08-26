// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSafeboxSizePacket : IMessage<GCSafeboxSizePacket>
    {
        private static readonly MessageParser<GCSafeboxSizePacket> _parser = new MessageParser<GCSafeboxSizePacket>(() => new GCSafeboxSizePacket());
        
        public static MessageParser<GCSafeboxSizePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSafeboxSizePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        public GCSafeboxSizePacket Clone() { return new GCSafeboxSizePacket(this); }

        public GCSafeboxSizePacket(GCSafeboxSizePacket other) : this()
        {
            size_ = other.size_;
        }

        public override bool Equals(object other) { return Equals(other as GCSafeboxSizePacket); }
        
        public bool Equals(GCSafeboxSizePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSafeboxSizePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
