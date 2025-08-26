// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCEmpirePacket : IMessage<GCEmpirePacket>
    {
        private static readonly MessageParser<GCEmpirePacket> _parser = new MessageParser<GCEmpirePacket>(() => new GCEmpirePacket());
        
        public static MessageParser<GCEmpirePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCEmpirePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        public GCEmpirePacket Clone() { return new GCEmpirePacket(this); }

        public GCEmpirePacket(GCEmpirePacket other) : this()
        {
            empire_ = other.empire_;
        }

        public override bool Equals(object other) { return Equals(other as GCEmpirePacket); }
        
        public bool Equals(GCEmpirePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCEmpirePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
