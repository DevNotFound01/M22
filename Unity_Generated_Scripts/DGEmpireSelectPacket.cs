// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGEmpireSelectPacket : IMessage<DGEmpireSelectPacket>
    {
        private static readonly MessageParser<DGEmpireSelectPacket> _parser = new MessageParser<DGEmpireSelectPacket>(() => new DGEmpireSelectPacket());
        
        public static MessageParser<DGEmpireSelectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGEmpireSelectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        public DGEmpireSelectPacket Clone() { return new DGEmpireSelectPacket(this); }

        public DGEmpireSelectPacket(DGEmpireSelectPacket other) : this()
        {
            empire_ = other.empire_;
        }

        public override bool Equals(object other) { return Equals(other as DGEmpireSelectPacket); }
        
        public bool Equals(DGEmpireSelectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGEmpireSelectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
