// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildWarReserveDeletePacket : IMessage<DGGuildWarReserveDeletePacket>
    {
        private static readonly MessageParser<DGGuildWarReserveDeletePacket> _parser = new MessageParser<DGGuildWarReserveDeletePacket>(() => new DGGuildWarReserveDeletePacket());
        
        public static MessageParser<DGGuildWarReserveDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildWarReserveDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        public DGGuildWarReserveDeletePacket Clone() { return new DGGuildWarReserveDeletePacket(this); }

        public DGGuildWarReserveDeletePacket(DGGuildWarReserveDeletePacket other) : this()
        {
            id_ = other.id_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildWarReserveDeletePacket); }
        
        public bool Equals(DGGuildWarReserveDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildWarReserveDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
