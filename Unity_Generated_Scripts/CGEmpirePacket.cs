// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGEmpirePacket : IMessage<CGEmpirePacket>
    {
        private static readonly MessageParser<CGEmpirePacket> _parser = new MessageParser<CGEmpirePacket>(() => new CGEmpirePacket());
        
        public static MessageParser<CGEmpirePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGEmpirePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        public CGEmpirePacket Clone() { return new CGEmpirePacket(this); }

        public CGEmpirePacket(CGEmpirePacket other) : this()
        {
            empire_ = other.empire_;
        }

        public override bool Equals(object other) { return Equals(other as CGEmpirePacket); }
        
        public bool Equals(CGEmpirePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGEmpirePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
