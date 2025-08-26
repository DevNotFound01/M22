// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildSearchPacket : IMessage<CGGuildSearchPacket>
    {
        private static readonly MessageParser<CGGuildSearchPacket> _parser = new MessageParser<CGGuildSearchPacket>(() => new CGGuildSearchPacket());
        
        public static MessageParser<CGGuildSearchPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildSearchPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString search_name_;
        public Google.Protobuf.ByteString SearchName
        {
            get { return search_name_; }
            set { search_name_ = value; }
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

        public CGGuildSearchPacket Clone() { return new CGGuildSearchPacket(this); }

        public CGGuildSearchPacket(CGGuildSearchPacket other) : this()
        {
            search_name_ = other.search_name_;
            page_type_ = other.page_type_;
            empire_ = other.empire_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildSearchPacket); }
        
        public bool Equals(CGGuildSearchPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildSearchPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
