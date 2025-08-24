// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPlayerChangeNamePacket : IMessage<CGPlayerChangeNamePacket>
    {
        private static readonly MessageParser<CGPlayerChangeNamePacket> _parser = new MessageParser<CGPlayerChangeNamePacket>(() => new CGPlayerChangeNamePacket());
        
        public static MessageParser<CGPlayerChangeNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPlayerChangeNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public CGPlayerChangeNamePacket Clone() { return new CGPlayerChangeNamePacket(this); }

        public CGPlayerChangeNamePacket(CGPlayerChangeNamePacket other) : this()
        {
            index_ = other.index_;
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as CGPlayerChangeNamePacket); }
        
        public bool Equals(CGPlayerChangeNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPlayerChangeNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
