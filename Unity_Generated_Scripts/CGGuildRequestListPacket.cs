// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildRequestListPacket : IMessage<CGGuildRequestListPacket>
    {
        private static readonly MessageParser<CGGuildRequestListPacket> _parser = new MessageParser<CGGuildRequestListPacket>(() => new CGGuildRequestListPacket());
        
        public static MessageParser<CGGuildRequestListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildRequestListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint page_number_;
        public uint PageNumber
        {
            get { return page_number_; }
            set { page_number_ = value; }
        }

        private uint page_type_;
        public uint PageType
        {
            get { return page_type_; }
            set { page_type_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        public CGGuildRequestListPacket Clone() { return new CGGuildRequestListPacket(this); }

        public CGGuildRequestListPacket(CGGuildRequestListPacket other) : this()
        {
            page_number_ = other.page_number_;
            page_type_ = other.page_type_;
            empire_ = other.empire_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildRequestListPacket); }
        
        public bool Equals(CGGuildRequestListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildRequestListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
