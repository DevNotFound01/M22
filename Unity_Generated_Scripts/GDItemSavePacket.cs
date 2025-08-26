// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDItemSavePacket : IMessage<GDItemSavePacket>
    {
        private static readonly MessageParser<GDItemSavePacket> _parser = new MessageParser<GDItemSavePacket>(() => new GDItemSavePacket());
        
        public static MessageParser<GDItemSavePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDItemSavePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemData data_;
        public TItemData Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GDItemSavePacket Clone() { return new GDItemSavePacket(this); }

        public GDItemSavePacket(GDItemSavePacket other) : this()
        {
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GDItemSavePacket); }
        
        public bool Equals(GDItemSavePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDItemSavePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
