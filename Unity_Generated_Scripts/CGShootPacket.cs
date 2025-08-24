// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGShootPacket : IMessage<CGShootPacket>
    {
        private static readonly MessageParser<CGShootPacket> _parser = new MessageParser<CGShootPacket>(() => new CGShootPacket());
        
        public static MessageParser<CGShootPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGShootPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        public CGShootPacket Clone() { return new CGShootPacket(this); }

        public CGShootPacket(CGShootPacket other) : this()
        {
            type_ = other.type_;
        }

        public override bool Equals(object other) { return Equals(other as CGShootPacket); }
        
        public bool Equals(CGShootPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGShootPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
