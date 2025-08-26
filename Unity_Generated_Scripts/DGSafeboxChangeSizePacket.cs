// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGSafeboxChangeSizePacket : IMessage<DGSafeboxChangeSizePacket>
    {
        private static readonly MessageParser<DGSafeboxChangeSizePacket> _parser = new MessageParser<DGSafeboxChangeSizePacket>(() => new DGSafeboxChangeSizePacket());
        
        public static MessageParser<DGSafeboxChangeSizePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGSafeboxChangeSizePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        public DGSafeboxChangeSizePacket Clone() { return new DGSafeboxChangeSizePacket(this); }

        public DGSafeboxChangeSizePacket(DGSafeboxChangeSizePacket other) : this()
        {
            size_ = other.size_;
        }

        public override bool Equals(object other) { return Equals(other as DGSafeboxChangeSizePacket); }
        
        public bool Equals(DGSafeboxChangeSizePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGSafeboxChangeSizePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
