// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAttributesToClientPacket : IMessage<GCAttributesToClientPacket>
    {
        private static readonly MessageParser<GCAttributesToClientPacket> _parser = new MessageParser<GCAttributesToClientPacket>(() => new GCAttributesToClientPacket());
        
        public static MessageParser<GCAttributesToClientPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAttributesToClientPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        private uint item_type_;
        public uint ItemType
        {
            get { return item_type_; }
            set { item_type_ = value; }
        }

        private int item_sub_type_;
        public int ItemSubType
        {
            get { return item_sub_type_; }
            set { item_sub_type_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Attribute> attrs_ = new Google.Protobuf.Collections.RepeatedField<Attribute>();
        public Google.Protobuf.Collections.RepeatedField<Attribute> Attrs { get { return attrs_; } }

        public GCAttributesToClientPacket Clone() { return new GCAttributesToClientPacket(this); }

        public GCAttributesToClientPacket(GCAttributesToClientPacket other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
            item_type_ = other.item_type_;
            item_sub_type_ = other.item_sub_type_;
            attrs_.Add(other.attrs_);
        }

        public override bool Equals(object other) { return Equals(other as GCAttributesToClientPacket); }
        
        public bool Equals(GCAttributesToClientPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAttributesToClientPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
