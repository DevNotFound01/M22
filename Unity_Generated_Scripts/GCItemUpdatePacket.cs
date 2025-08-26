// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCItemUpdatePacket : IMessage<GCItemUpdatePacket>
    {
        private static readonly MessageParser<GCItemUpdatePacket> _parser = new MessageParser<GCItemUpdatePacket>(() => new GCItemUpdatePacket());
        
        public static MessageParser<GCItemUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCItemUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemData data_;
        public TItemData Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GCItemUpdatePacket Clone() { return new GCItemUpdatePacket(this); }

        public GCItemUpdatePacket(GCItemUpdatePacket other) : this()
        {
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GCItemUpdatePacket); }
        
        public bool Equals(GCItemUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCItemUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
