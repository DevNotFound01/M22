// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGReportPacket : IMessage<CGReportPacket>
    {
        private static readonly MessageParser<CGReportPacket> _parser = new MessageParser<CGReportPacket>(() => new CGReportPacket());
        
        public static MessageParser<CGReportPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGReportPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint key_;
        public uint Key
        {
            get { return key_; }
            set { key_ = value; }
        }

        public CGReportPacket Clone() { return new CGReportPacket(this); }

        public CGReportPacket(CGReportPacket other) : this()
        {
            key_ = other.key_;
        }

        public override bool Equals(object other) { return Equals(other as CGReportPacket); }
        
        public bool Equals(CGReportPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGReportPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
