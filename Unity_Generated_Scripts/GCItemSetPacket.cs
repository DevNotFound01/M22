// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCItemSetPacket : IMessage<GCItemSetPacket>
    {
        private static readonly MessageParser<GCItemSetPacket> _parser = new MessageParser<GCItemSetPacket>(() => new GCItemSetPacket());
        
        public static MessageParser<GCItemSetPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCItemSetPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemData data_;
        public TItemData Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        private bool highlight_;
        public bool Highlight
        {
            get { return highlight_; }
            set { highlight_ = value; }
        }

        public GCItemSetPacket Clone() { return new GCItemSetPacket(this); }

        public GCItemSetPacket(GCItemSetPacket other) : this()
        {
            data_ = other.data_;
            highlight_ = other.highlight_;
        }

        public override bool Equals(object other) { return Equals(other as GCItemSetPacket); }
        
        public bool Equals(GCItemSetPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCItemSetPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
