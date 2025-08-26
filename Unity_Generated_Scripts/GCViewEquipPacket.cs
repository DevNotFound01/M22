// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCViewEquipPacket : IMessage<GCViewEquipPacket>
    {
        private static readonly MessageParser<GCViewEquipPacket> _parser = new MessageParser<GCViewEquipPacket>(() => new GCViewEquipPacket());
        
        public static MessageParser<GCViewEquipPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCViewEquipPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> equips_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Equips { get { return equips_; } }

        public GCViewEquipPacket Clone() { return new GCViewEquipPacket(this); }

        public GCViewEquipPacket(GCViewEquipPacket other) : this()
        {
            vid_ = other.vid_;
            equips_.Add(other.equips_);
        }

        public override bool Equals(object other) { return Equals(other as GCViewEquipPacket); }
        
        public bool Equals(GCViewEquipPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCViewEquipPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
