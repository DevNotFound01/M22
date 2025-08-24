// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPlayerDeletePacket : IMessage<CGPlayerDeletePacket>
    {
        private static readonly MessageParser<CGPlayerDeletePacket> _parser = new MessageParser<CGPlayerDeletePacket>(() => new CGPlayerDeletePacket());
        
        public static MessageParser<CGPlayerDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPlayerDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private Google.Protobuf.ByteString private_code_;
        public Google.Protobuf.ByteString PrivateCode
        {
            get { return private_code_; }
            set { private_code_ = value; }
        }

        public CGPlayerDeletePacket Clone() { return new CGPlayerDeletePacket(this); }

        public CGPlayerDeletePacket(CGPlayerDeletePacket other) : this()
        {
            index_ = other.index_;
            private_code_ = other.private_code_;
        }

        public override bool Equals(object other) { return Equals(other as CGPlayerDeletePacket); }
        
        public bool Equals(CGPlayerDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPlayerDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
