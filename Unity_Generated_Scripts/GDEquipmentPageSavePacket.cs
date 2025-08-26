// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDEquipmentPageSavePacket : IMessage<GDEquipmentPageSavePacket>
    {
        private static readonly MessageParser<GDEquipmentPageSavePacket> _parser = new MessageParser<GDEquipmentPageSavePacket>(() => new GDEquipmentPageSavePacket());
        
        public static MessageParser<GDEquipmentPageSavePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDEquipmentPageSavePacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TEquipmentChangerTable> pages_ = new Google.Protobuf.Collections.RepeatedField<TEquipmentChangerTable>();
        public Google.Protobuf.Collections.RepeatedField<TEquipmentChangerTable> Pages { get { return pages_; } }

        public GDEquipmentPageSavePacket Clone() { return new GDEquipmentPageSavePacket(this); }

        public GDEquipmentPageSavePacket(GDEquipmentPageSavePacket other) : this()
        {
            pages_.Add(other.pages_);
        }

        public override bool Equals(object other) { return Equals(other as GDEquipmentPageSavePacket); }
        
        public bool Equals(GDEquipmentPageSavePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDEquipmentPageSavePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
