// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCRunePagePacket : IMessage<GCRunePagePacket>
    {
        private static readonly MessageParser<GCRunePagePacket> _parser = new MessageParser<GCRunePagePacket>(() => new GCRunePagePacket());
        
        public static MessageParser<GCRunePagePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCRunePagePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TRunePageData data_;
        public TRunePageData Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GCRunePagePacket Clone() { return new GCRunePagePacket(this); }

        public GCRunePagePacket(GCRunePagePacket other) : this()
        {
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GCRunePagePacket); }
        
        public bool Equals(GCRunePagePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCRunePagePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
