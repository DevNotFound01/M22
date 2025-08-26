// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGLoginVersionCheckPacket : IMessage<CGLoginVersionCheckPacket>
    {
        private static readonly MessageParser<CGLoginVersionCheckPacket> _parser = new MessageParser<CGLoginVersionCheckPacket>(() => new CGLoginVersionCheckPacket());
        
        public static MessageParser<CGLoginVersionCheckPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGLoginVersionCheckPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString version_;
        public Google.Protobuf.ByteString Version
        {
            get { return version_; }
            set { version_ = value; }
        }

        public CGLoginVersionCheckPacket Clone() { return new CGLoginVersionCheckPacket(this); }

        public CGLoginVersionCheckPacket(CGLoginVersionCheckPacket other) : this()
        {
            version_ = other.version_;
        }

        public override bool Equals(object other) { return Equals(other as CGLoginVersionCheckPacket); }
        
        public bool Equals(CGLoginVersionCheckPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGLoginVersionCheckPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
