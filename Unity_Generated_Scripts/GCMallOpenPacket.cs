// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMallOpenPacket : IMessage<GCMallOpenPacket>
    {
        private static readonly MessageParser<GCMallOpenPacket> _parser = new MessageParser<GCMallOpenPacket>(() => new GCMallOpenPacket());
        
        public static MessageParser<GCMallOpenPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMallOpenPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        public GCMallOpenPacket Clone() { return new GCMallOpenPacket(this); }

        public GCMallOpenPacket(GCMallOpenPacket other) : this()
        {
            size_ = other.size_;
        }

        public override bool Equals(object other) { return Equals(other as GCMallOpenPacket); }
        
        public bool Equals(GCMallOpenPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMallOpenPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
