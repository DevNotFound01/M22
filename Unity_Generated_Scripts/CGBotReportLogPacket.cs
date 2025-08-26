// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGBotReportLogPacket : IMessage<CGBotReportLogPacket>
    {
        private static readonly MessageParser<CGBotReportLogPacket> _parser = new MessageParser<CGBotReportLogPacket>(() => new CGBotReportLogPacket());
        
        public static MessageParser<CGBotReportLogPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGBotReportLogPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString type_;
        public Google.Protobuf.ByteString Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private Google.Protobuf.ByteString detail_;
        public Google.Protobuf.ByteString Detail
        {
            get { return detail_; }
            set { detail_ = value; }
        }

        public CGBotReportLogPacket Clone() { return new CGBotReportLogPacket(this); }

        public CGBotReportLogPacket(CGBotReportLogPacket other) : this()
        {
            type_ = other.type_;
            detail_ = other.detail_;
        }

        public override bool Equals(object other) { return Equals(other as CGBotReportLogPacket); }
        
        public bool Equals(CGBotReportLogPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGBotReportLogPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
