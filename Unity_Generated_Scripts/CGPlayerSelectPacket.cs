// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPlayerSelectPacket : IMessage<CGPlayerSelectPacket>
    {
        private static readonly MessageParser<CGPlayerSelectPacket> _parser = new MessageParser<CGPlayerSelectPacket>(() => new CGPlayerSelectPacket());
        
        public static MessageParser<CGPlayerSelectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPlayerSelectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        public CGPlayerSelectPacket Clone() { return new CGPlayerSelectPacket(this); }

        public CGPlayerSelectPacket(CGPlayerSelectPacket other) : this()
        {
            index_ = other.index_;
        }

        public override bool Equals(object other) { return Equals(other as CGPlayerSelectPacket); }
        
        public bool Equals(CGPlayerSelectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPlayerSelectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
