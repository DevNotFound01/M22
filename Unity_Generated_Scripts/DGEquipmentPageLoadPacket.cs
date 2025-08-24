// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGEquipmentPageLoadPacket : IMessage<DGEquipmentPageLoadPacket>
    {
        private static readonly MessageParser<DGEquipmentPageLoadPacket> _parser = new MessageParser<DGEquipmentPageLoadPacket>(() => new DGEquipmentPageLoadPacket());
        
        public static MessageParser<DGEquipmentPageLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGEquipmentPageLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TEquipmentChangerTable> equipments_ = new Google.Protobuf.Collections.RepeatedField<TEquipmentChangerTable>();
        public Google.Protobuf.Collections.RepeatedField<TEquipmentChangerTable> Equipments { get { return equipments_; } }

        public DGEquipmentPageLoadPacket Clone() { return new DGEquipmentPageLoadPacket(this); }

        public DGEquipmentPageLoadPacket(DGEquipmentPageLoadPacket other) : this()
        {
            pid_ = other.pid_;
            equipments_.Add(other.equipments_);
        }

        public override bool Equals(object other) { return Equals(other as DGEquipmentPageLoadPacket); }
        
        public bool Equals(DGEquipmentPageLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGEquipmentPageLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
