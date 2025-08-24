// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGHackPacket : IMessage<CGHackPacket>
    {
        private static readonly MessageParser<CGHackPacket> _parser = new MessageParser<CGHackPacket>(() => new CGHackPacket());
        
        public static MessageParser<CGHackPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGHackPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString buf_;
        public Google.Protobuf.ByteString Buf
        {
            get { return buf_; }
            set { buf_ = value; }
        }

        public CGHackPacket Clone() { return new CGHackPacket(this); }

        public CGHackPacket(CGHackPacket other) : this()
        {
            buf_ = other.buf_;
        }

        public override bool Equals(object other) { return Equals(other as CGHackPacket); }
        
        public bool Equals(CGHackPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGHackPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
