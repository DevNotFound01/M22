// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDItemDestroyLogPacket : IMessage<GDItemDestroyLogPacket>
    {
        private static readonly MessageParser<GDItemDestroyLogPacket> _parser = new MessageParser<GDItemDestroyLogPacket>(() => new GDItemDestroyLogPacket());
        
        public static MessageParser<GDItemDestroyLogPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDItemDestroyLogPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemData item_;
        public TItemData Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        public GDItemDestroyLogPacket Clone() { return new GDItemDestroyLogPacket(this); }

        public GDItemDestroyLogPacket(GDItemDestroyLogPacket other) : this()
        {
            item_ = other.item_;
            type_ = other.type_;
        }

        public override bool Equals(object other) { return Equals(other as GDItemDestroyLogPacket); }
        
        public bool Equals(GDItemDestroyLogPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDItemDestroyLogPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
