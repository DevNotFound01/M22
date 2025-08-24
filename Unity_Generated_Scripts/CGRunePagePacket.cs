// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGRunePagePacket : IMessage<CGRunePagePacket>
    {
        private static readonly MessageParser<CGRunePagePacket> _parser = new MessageParser<CGRunePagePacket>(() => new CGRunePagePacket());
        
        public static MessageParser<CGRunePagePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGRunePagePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TRunePageData data_;
        public TRunePageData Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public CGRunePagePacket Clone() { return new CGRunePagePacket(this); }

        public CGRunePagePacket(CGRunePagePacket other) : this()
        {
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as CGRunePagePacket); }
        
        public bool Equals(CGRunePagePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGRunePagePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
